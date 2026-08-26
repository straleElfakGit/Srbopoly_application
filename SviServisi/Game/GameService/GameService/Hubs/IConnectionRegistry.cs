namespace GameService.Hubs;

public interface IConnectionRegistry
{
    void Register(string connectionId, Guid gameId, int playerId);
    void Unregister(string connectionId);
    (Guid GameId, int PlayerId)? Get(string connectionId);
    int GetActiveConnectionCount(Guid gameId);
}