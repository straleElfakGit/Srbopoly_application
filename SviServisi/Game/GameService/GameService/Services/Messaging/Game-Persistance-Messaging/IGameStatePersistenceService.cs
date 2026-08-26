namespace GameService.Services.Messaging.PersistanceMessaging;

using GameService.Model;

public interface IGameStatePersistenceService
{
    Task SaveAsync(Guid gameId, GameState state);
    Task<GameState?> LoadAsync(Guid gameId);
    Task DeleteAsync(Guid gameId);
}