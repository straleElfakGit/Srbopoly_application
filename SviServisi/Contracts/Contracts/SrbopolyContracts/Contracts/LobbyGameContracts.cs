using Srbopoly.Contracts.Enums;

namespace Srbopoly.Contracts;

public record GameParticipant(int UserId, string Username, int TurnOrder, Color Color);

public record GameStartedMessage(Guid GameId, IReadOnlyList<GameParticipant> Players, int MaxTurns);