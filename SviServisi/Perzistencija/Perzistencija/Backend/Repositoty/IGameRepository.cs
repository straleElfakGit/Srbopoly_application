using Backend.Persistence.Entities;

namespace Backend.Repository;

public interface IGameRepository
{
    Task<GameEntity?> GetByIdAsync(Guid gameId);
    Task UpsertAsync(GameEntity entity);
    Task DeleteAsync(Guid gameId);
}