namespace GameService.Services.GameLogicService;

using Microsoft.AspNetCore.SignalR;
using GameService.Hubs;
using GameService.Services.GameSessionService;
using GameService.Model.Enums;
using GameService.Services.GameBuilderService;
using GameService.Services.GameLogicService.Commands;
using GameService.Services.Messaging.PersistanceMessaging;
using GameService.Services.Helpers;

public class TurnTimeoutMonitor : BackgroundService
{
    private readonly IGameSessionManager _sessionManager;
    private readonly IGameFactory _gameFactory;
    private readonly IHubContext<GameHub> _hubContext;

    private readonly IConnectionRegistry _connections;
    private readonly IGameStatePersistenceService _persistenceService;

    private readonly TimeSpan _timeout;
    private readonly TimeSpan _pollInterval;

    public TurnTimeoutMonitor(
        IGameSessionManager sessionManager,
        IGameFactory gameFactory,
        IHubContext<GameHub> hubContext,
        IConnectionRegistry connections,
        IGameStatePersistenceService persistenceService,
        IConfiguration configuration)
    {
        _sessionManager = sessionManager;
        _gameFactory = gameFactory;
        _hubContext = hubContext;
        _connections = connections;
        _persistenceService = persistenceService;
        _timeout = TimeSpan.FromSeconds(configuration.GetValue("TurnTimeout:Seconds", 60));
        _pollInterval = TimeSpan.FromSeconds(configuration.GetValue("TurnTimeout:PollIntervalSeconds", 5));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(_pollInterval, stoppingToken);

            foreach (var session in _sessionManager.GetActiveSessions())
            {
                if (session.State.CurrentTurn.Phase == TurnPhase.GameOver)
                    continue;

                if (_connections.GetActiveConnectionCount(session.GameId) == 0)
                {
                    await AutoPauseAsync(session);
                    continue;
                }

                if (DateTime.UtcNow - session.LastActivityUtc < _timeout)
                    continue;

                await ForceTimeoutActionAsync(session);
            }
        }
    }

    private async Task ForceTimeoutActionAsync(GameSession session)
    {
        var events = await session.ExecuteAsync(state =>
        {
            var command = TurnTimeoutResolver.ResolveTimeoutCommand(state);
            if (command is null)
                return (IReadOnlyList<IGameEvent>)Array.Empty<IGameEvent>();

            var game = _gameFactory.Create(state);
            var result = game.Handle(command);
            return result.Success ? result.Events : Array.Empty<IGameEvent>();
        });

        if (events.Count > 0)
        {
            var batch = new GameEventBatch(session.GameId, session.State.Version, events);
            await _hubContext.Clients.Group(session.GameId.ToString()).SendAsync("GameEvents", batch);
        }

        await GameLifecycleHelper.HandleIfGameOverAsync(
            session.GameId, session.State, _sessionManager, _persistenceService);
    }

    private async Task AutoPauseAsync(GameSession session)
    {
        await _persistenceService.SaveAsync(session.GameId, session.State);
        _sessionManager.RemoveSession(session.GameId);
    }
}