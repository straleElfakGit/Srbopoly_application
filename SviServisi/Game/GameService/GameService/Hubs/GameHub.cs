namespace GameService.Hubs;

using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;

using GameService.Services.GameLogicService.Commands;
using GameService.Services.GameSessionService;
using GameService.Services.GameBuilderService;
using GameService.Services.GameLogicService;
using GameService.Services.Mappers;
using GameService.Services.Messaging.PersistanceMessaging;
using GameService.Services.Helpers;

[Authorize]
public class GameHub : Hub
{
    private readonly IGameSessionManager _sessionManager;
    private readonly IGameFactory _gameFactory;
    private readonly IConnectionRegistry _connections;
    private readonly IGameStatePersistenceService _persistenceService;

    public GameHub(
        IGameSessionManager sessionManager, 
        IGameFactory gameFactory, 
        IConnectionRegistry connections,
        IGameStatePersistenceService persistenceService
        )
    {
        _sessionManager = sessionManager;
        _gameFactory = gameFactory;
        _connections = connections;
        _persistenceService = persistenceService;
    }

    private string ExternalUserId =>
        Context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
        ?? throw new HubException("Token does not contain a user identifier");

    public async Task JoinGame(Guid gameId)
    {
        GameSession session;
        try
        {
            session = await GetOrRestoreSessionAsync(gameId);
        }
        catch (InvalidOperationException)
        {
            throw new HubException("Game not found");
        }

        var userId = int.Parse(ExternalUserId);
        var player = session.State.Players.FirstOrDefault(p => p.Id == userId);
        if (player is null)
            throw new HubException("You are not a participant of this game");

        _connections.Register(Context.ConnectionId, gameId, player.Id);
        await Groups.AddToGroupAsync(Context.ConnectionId, gameId.ToString());
        
        var snapshot = GameStateSnapshotMapper.ToSnapshot(session.State);
        await Clients.Caller.SendAsync("GameSnapshot", snapshot);
    }

    public async Task<CommandResult> SendCommand(ICommand command)
    {
        var identity = _connections.Get(Context.ConnectionId);
        if (identity is null)
            throw new HubException("Not joined to any game");

        
        var session = GetSession(identity.Value.GameId);

        var trustedCommand = command.WithPlayerId(identity.Value.PlayerId);

        var result = await session.ExecuteAsync(state =>
        {
            var game = _gameFactory.Create(state);
            return game.Handle(trustedCommand);
        });

        if (result.Success)
        {
            var batch = new GameEventBatch(identity.Value.GameId, session.State.Version, result.Events);
            await Clients.Group(identity.Value.GameId.ToString()).SendAsync("GameEvents", batch); 

            await GameLifecycleHelper.HandleIfGameOverAsync(
                identity.Value.GameId, session.State, _sessionManager, _persistenceService);  
        }

        return result;
    }


    public async Task RequestPause()
    {
        var identity = _connections.Get(Context.ConnectionId);
        if (identity is null)
            throw new HubException("Not joined to any game");

        var session = GetSession(identity.Value.GameId);

        var (allVoted, votedPlayerIds) = await session.TogglePauseVoteAsync(identity.Value.PlayerId);

        if (allVoted)
        {
            await _persistenceService.SaveAsync(session.GameId, session.State);
            _sessionManager.RemoveSession(session.GameId);
            await Clients.Group(identity.Value.GameId.ToString()).SendAsync("GamePaused");
        }
        else
        {
            await Clients.Group(identity.Value.GameId.ToString()).SendAsync("PauseVoteUpdated", votedPlayerIds);
        }
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _connections.Unregister(Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }

    private async Task<GameSession> GetOrRestoreSessionAsync(Guid gameId)
    {
        return await _sessionManager.GetOrRestoreAsync(gameId, async () =>
        {
            var loadedState = await _persistenceService.LoadAsync(gameId);
            if (loadedState is not null)
                await _persistenceService.DeleteAsync(gameId);
            return loadedState;
        });
    }

    private GameSession GetSession(Guid gameId)
    {
        var session = _sessionManager.GetSession(gameId);
        if (session is null)
            throw new HubException("Game not found");
        return session;
    }
}