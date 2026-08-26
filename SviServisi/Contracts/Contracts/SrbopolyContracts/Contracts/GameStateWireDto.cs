using Srbopoly.Contracts.Enums;

namespace Srbopoly.Contracts;

public record GameStateWireDto(
    Guid GameId,
    long Version,
    int MaxTurns,
    int CurrentRound,
    int CurrentPlayerIndex,
    int CurrentTurnPlayerId,
    string CurrentTurnPhase,
    int? PendingPurchaseFieldId,
    IReadOnlyList<int> ChanceDeckCardIds,
    IReadOnlyList<int> SurpriseDeckCardIds,
    IReadOnlyList<PlayerWireDto> Players,
    IReadOnlyList<FieldStateWireDto> FieldStates);

public record PlayerWireDto(
    int PlayerId, string Name, int Position, int Money,
    bool IsInJail, int JailTurnsSpent, bool IsBankrupt, int ConsecutiveDoubles,
    Color Color,
    int? HasChanceGetOutOfJailCard, int? HasSurpriseGetOutOfJailCard);

public record FieldStateWireDto(int FieldId, int? OwnerId, bool IsMortgaged, int HouseCount);