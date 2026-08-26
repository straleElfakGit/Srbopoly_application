namespace GameService.Services.GameSessionService;

using GameService.Model;

public class GameSession
{
    public Guid GameId { get; }
    public GameState State { get; }
    public DateTime LastActivityUtc { get; private set; } = DateTime.UtcNow;
    private readonly HashSet<int> _pauseVotes = new();

    private readonly SemaphoreSlim _lock = new(1, 1);

    public GameSession(Guid gameId, GameState state)
    {
        GameId = gameId;
        State = state;
    }

    public async Task<T> ExecuteAsync<T>(Func<GameState, T> action)
    {
        await _lock.WaitAsync();
        try
        {
            LastActivityUtc = DateTime.UtcNow;
            return action(State);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<(bool AllVoted, IReadOnlyList<int> VotedPlayerIds)> TogglePauseVoteAsync(int playerId)
    {
        await _lock.WaitAsync();
        try
        {
            if (!_pauseVotes.Remove(playerId))
                _pauseVotes.Add(playerId);

            var activePlayers = State.Players.Where(p => !p.IsBankrupt).Select(p => p.Id).ToHashSet();
            var allVoted = activePlayers.Count > 0 && activePlayers.SetEquals(_pauseVotes.Intersect(activePlayers));
            return (allVoted, _pauseVotes.ToList());
        }
        finally { _lock.Release(); }
    }

    public async Task ClearPauseVotesAsync()
    {
        await _lock.WaitAsync();
        try 
        { 
            _pauseVotes.Clear(); 
        }
        finally 
        { 
            _lock.Release(); 
        }
    }
}