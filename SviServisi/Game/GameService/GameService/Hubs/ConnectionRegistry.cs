namespace GameService.Hubs;

using System.Collections.Concurrent;

public class ConnectionRegistry : IConnectionRegistry
{
    private readonly ConcurrentDictionary<string, (Guid GameId, int PlayerId)> _connections = new();

    public void Register(string connectionId, Guid gameId, int playerId) =>
        _connections[connectionId] = (gameId, playerId);

    public void Unregister(string connectionId) => _connections.TryRemove(connectionId, out _);

    public (Guid GameId, int PlayerId)? Get(string connectionId) =>
        _connections.TryGetValue(connectionId, out var identity) ? identity : null;

    public int GetActiveConnectionCount(Guid gameId) =>
        _connections.Values.Count(c => c.GameId == gameId);
}