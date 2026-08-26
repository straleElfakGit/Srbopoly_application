namespace GameService.Services.GameLogicService;

public record GameEventBatch(Guid GameId, long Version, IReadOnlyList<IGameEvent> Events);