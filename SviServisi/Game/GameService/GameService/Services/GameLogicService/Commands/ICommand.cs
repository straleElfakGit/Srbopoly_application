namespace GameService.Services.GameLogicService.Commands;

public partial interface ICommand
{
    int PlayerId { get; init; }
    ICommand WithPlayerId(int playerId);
    HandlerOutcome Execute(TurnContext context);
    CommandExecutable IsExecutable(TurnContext context);
}

public record CommandResult(bool Success, IReadOnlyList<IGameEvent> Events, string? Error = null)
{
    public static CommandResult Ok(IReadOnlyList<IGameEvent> events) => new(true, events);
    public static CommandResult Fail(string error) => new(false, Array.Empty<IGameEvent>(), error);
}

public record HandlerOutcome(bool Success, string? Error = null)
{
    public static HandlerOutcome Ok() => new(true);
    public static HandlerOutcome Fail(string error) => new(false, error);
}

public record CommandExecutable(bool Success, string? Error = null)
{
    public static CommandExecutable Yes() => new(true);
    public static CommandExecutable No(string error) => new(false, error);
}