namespace GameService.Model.Dto;

public record GameStateSnapshotDto(
    long Version,
    IReadOnlyList<PlayerDto> Players,
    IReadOnlyList<FieldStateDto> Fields,
    int CurrentPlayerIndex,
    ActiveTurnState CurrentTurn,
    DiceRoll? LastDiceRoll,
    int ChanceDeckRemaining,
    int SurpriseDeckRemaining);