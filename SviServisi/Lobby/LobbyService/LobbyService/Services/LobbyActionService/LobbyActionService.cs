using LobbyService.Model;
using Srbopoly.Contracts.Enums;
using Srbopoly.Contracts;
using LobbyService.Messaging;

namespace LobbyService;

public class LobbyActionManager : ILobbyActionService
{
    private readonly ILobbyService _lobbyService;
    private readonly IGameLifecyclePublisher _gameLifecyclePublisher;

    public LobbyActionManager(ILobbyService lobbyService, IGameLifecyclePublisher gameLifecyclePublisher)
    {
        _lobbyService = lobbyService;
        _gameLifecyclePublisher = gameLifecyclePublisher;
    }

    public async Task<Lobby> ChangeColorAsync(string accessCode, int userId, Color newColor)
    {
        var lobby = await _lobbyService.GetLobbyAsync(accessCode);
        if (lobby == null) 
            throw new Exception("Lobi ne postoji.");

        await lobby.Semaphore.WaitAsync();
        try
        {
            var player = lobby.Players.FirstOrDefault(p => p.UserId == userId);
            if (player == null) 
                throw new Exception("Igrač nije u lobiju.");

            if (lobby.Players.Any(p => p.Color == newColor && p.UserId != userId))
                throw new Exception("Boja je već zauzeta.");

            player.Color = newColor;
            return lobby;
        }
        finally
        {
            lobby.Semaphore.Release();
        }
    }

    public async Task<Lobby> ToggleReadyAsync(string accessCode, int userId)
    {
        var lobby = await _lobbyService.GetLobbyAsync(accessCode);
        if (lobby == null) throw new Exception("Lobi ne postoji.");

        await lobby.Semaphore.WaitAsync();
        try
        {
            var player = lobby.Players.FirstOrDefault(p => p.UserId == userId);
            if (player != null)
            {
                player.IsReady = !player.IsReady;
            }
            return lobby;
        }
        finally
        {
            lobby.Semaphore.Release();
        }
    }

    public async Task<Lobby> RollDiceAsync(string accessCode, int userId, int rolledNumber)
    {
        var lobby = await _lobbyService.GetLobbyAsync(accessCode);
        if (lobby == null) throw new Exception("Lobi ne postoji.");

        await lobby.Semaphore.WaitAsync();
        try
        {
            var player = lobby.Players.FirstOrDefault(p => p.UserId == userId);
            if (player != null)
            {
                player.RolledNumber = rolledNumber;
            }
            return lobby;
        }
        finally
        {
            lobby.Semaphore.Release();
        }
    }

    public async Task<Lobby> SetMaxPlayCount(string accessCode, int userId, int maxPlayCout)
    {
        if(maxPlayCout <= 25)
            throw new Exception("Maksimalan broj poteza mora biti veci od 25.");
        var lobby = await _lobbyService.GetLobbyAsync(accessCode);
        if (lobby == null) 
            throw new Exception("Lobi ne postoji.");
        await lobby.Semaphore.WaitAsync();
        try
        {
            if (lobby.HostUserId != userId)
                throw new Exception("Samo host može promeni maksimalan broj poteza u igri.");
            lobby.MaxPlayCout = maxPlayCout;
            return lobby;
        }
        finally
        {
            lobby.Semaphore.Release();
        }
    }

    public async Task<Guid> StartGameAsync(string accessCode, int userId)
    {
        var lobby = await _lobbyService.GetLobbyAsync(accessCode);
        if (lobby == null) 
            throw new Exception("Lobi ne postoji.");

        List<LobbyPlayer> orderedPlayers;

        await lobby.Semaphore.WaitAsync();
        try
        {
            if (lobby.HostUserId != userId)
                throw new Exception("Samo host može započeti igru.");

            if (lobby.Players.Count < 3)
                throw new Exception("Potrebno je najmanje 3 igrača za početak igre.");

            if (!lobby.Players.All(p => p.IsReady))
                throw new Exception("Nisu svi igrači spremni.");
            
            orderedPlayers = lobby.Players.OrderByDescending(p => p.RolledNumber).ToList();
        }
        finally
        {
            lobby.Semaphore.Release();
        }

        var gameId = Guid.NewGuid();
        var participants = orderedPlayers
            .Select((p, index) => new GameParticipant(p.UserId, p.Username, index + 1, p.Color))
            .ToList();

        await _gameLifecyclePublisher.PublishGameStartedAsync(
            new GameStartedMessage(gameId, participants, lobby.MaxPlayCout));

        await _lobbyService.DeleteLobbyAsync(accessCode);


        return gameId;
    }
}