namespace Srbopoly.Contracts;

public record GameStateSaveRequestedMessage(Guid GameId, string StateJson, long Version, DateTime SavedAtUtc);

public record GameStateDeleteRequestedMessage(Guid GameId);