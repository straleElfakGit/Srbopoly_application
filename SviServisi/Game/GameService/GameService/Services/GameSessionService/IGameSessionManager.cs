namespace GameService.Services.GameSessionService;

using GameService.Model;

public interface IGameSessionManager
{
    GameSession CreateSession(Guid gameId, GameState initialState);
    GameSession? GetSession(Guid gameId);
    void RemoveSession(Guid gameId);
    IReadOnlyCollection<GameSession> GetActiveSessions();
    Task<GameSession> GetOrRestoreAsync(Guid gameId, Func<Task<GameState?>> loadFromPersistence);
}