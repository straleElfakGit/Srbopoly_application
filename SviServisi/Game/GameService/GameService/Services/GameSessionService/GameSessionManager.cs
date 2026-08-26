namespace GameService.Services.GameSessionService;

using System.Collections.Concurrent;
using GameService.Model;

public class GameSessionManager : IGameSessionManager
{
    private readonly ConcurrentDictionary<Guid, GameSession> _sessions = new();
    private readonly ConcurrentDictionary<Guid, SemaphoreSlim> _restoreLocks = new();

    public GameSession CreateSession(Guid gameId, GameState initialState)
    {
        var session = new GameSession(gameId, initialState);
        _sessions[gameId] = session;
        return session;
    }

    public IReadOnlyCollection<GameSession> GetActiveSessions() => _sessions.Values.ToList();

    public GameSession? GetSession(Guid gameId) =>
        _sessions.TryGetValue(gameId, out var session) ? session : null;

    public void RemoveSession(Guid gameId) => _sessions.TryRemove(gameId, out _);

    public async Task<GameSession> GetOrRestoreAsync(Guid gameId, Func<Task<GameState?>> loadFromPersistence)
    {
        if (_sessions.TryGetValue(gameId, out var existing))
            return existing;

        var gate = _restoreLocks.GetOrAdd(gameId, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync();
        try
        {
            if (_sessions.TryGetValue(gameId, out existing))
                return existing;

            var state = await loadFromPersistence()
                ?? throw new InvalidOperationException($"Game {gameId} not found in persistence");

            var session = new GameSession(gameId, state);
            _sessions[gameId] = session;
            return session;
        }
        finally
        {
            gate.Release();
            _restoreLocks.TryRemove(gameId, out _);
        }
    }
}