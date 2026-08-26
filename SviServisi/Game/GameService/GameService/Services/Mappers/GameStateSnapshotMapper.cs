namespace GameService.Services.Mappers;

using GameService.Model;
using GameService.Model.Dto;
using GameService.Model.Fields;

public static class GameStateSnapshotMapper
{
    public static GameStateSnapshotDto ToSnapshot(GameState state) => new(
        Version: state.Version,
        Players: state.Players.Select(ToPlayerDto).ToList(),
        Fields: state.Board.Fields.Select(ToFieldStateDto).ToList(),
        CurrentPlayerIndex: state.CurrentPlayerIndex,
        CurrentTurn: state.CurrentTurn,
        LastDiceRoll: state.LastDiceRoll,
        ChanceDeckRemaining: state.ChanceDeck.Count,
        SurpriseDeckRemaining: state.SurpriseDeck.Count);

    private static PlayerDto ToPlayerDto(Player p) => new(
        p.Id, p.Name, p.Position, p.Money,
        p.IsInJail, p.JailTurnsSpent, p.IsBankrupt, p.ConsecutiveDoubles,
        p.Color,
        p.HeldGetOutOfJailCards.Select(c => c.DeckType).ToList());

    private static FieldStateDto ToFieldStateDto(Field field) => field switch
    {
        PropertyField p => new FieldStateDto(p.Id, p.OwnerId, p.IsMortgaged, (p as CityField)?.HouseCount ?? 0),
        _ => new FieldStateDto(field.Id, null, false, 0)
    };
}