namespace GameService.Services.Mappers;

using GameService.Model;
using GameService.Model.Fields;
using GameService.Services.GameBuilderService;
using GameService.Model.Enums;
using Srbopoly.Contracts;
using GameService.Model.CardCatalog;

public static class GameStateWireMapper
{
    public static GameStateWireDto ToWireDto(Guid gameId, GameState state) => new(
        GameId: gameId,
        Version: state.Version,
        MaxTurns: state.MaxTurns,
        CurrentRound: state.CurrentRound,
        CurrentPlayerIndex: state.CurrentPlayerIndex,
        CurrentTurnPlayerId: state.CurrentTurn.PlayerId,
        CurrentTurnPhase: state.CurrentTurn.Phase.ToString(),
        PendingPurchaseFieldId: state.CurrentTurn.PendingPurchaseFieldId,
        ChanceDeckCardIds: state.ChanceDeck.Cards,
        SurpriseDeckCardIds: state.SurpriseDeck.Cards,
        Players: state.Players.Select(ToPlayerWireDto).ToList(),
        FieldStates: state.Board.Fields.OfType<PropertyField>().Select(ToFieldStateWireDto).ToList());

    private static PlayerWireDto ToPlayerWireDto(Player p) => new(
        p.Id, p.Name, p.Position, p.Money,
        p.IsInJail, p.JailTurnsSpent, p.IsBankrupt, p.ConsecutiveDoubles,
        p.Color,
        p.HeldGetOutOfJailCards.FirstOrDefault(c => c.DeckType == CardDeckType.ChanseCardDeck).CardId is var chanceId && chanceId != 0 ? chanceId : null,
        p.HeldGetOutOfJailCards.FirstOrDefault(c => c.DeckType == CardDeckType.SurpriseCardDeck).CardId is var surpriseId && surpriseId != 0 ? surpriseId : null);

    private static FieldStateWireDto ToFieldStateWireDto(PropertyField f) => new(
        f.Id, f.OwnerId, f.IsMortgaged, f is CityField city ? city.HouseCount : 0);

    public static GameState FromWireDto(GameStateWireDto dto)
    {
        var board = BoardFactory.CreateStandard();
        ApplyFieldStates(board, dto.FieldStates);

        return new GameState
        {
            Board = board,
            Players = dto.Players.Select(ToPlayer).ToList(),
            CurrentPlayerIndex = dto.CurrentPlayerIndex,
            CurrentTurn = new ActiveTurnState
            {
                PlayerId = dto.CurrentTurnPlayerId,
                Phase = Enum.Parse<TurnPhase>(dto.CurrentTurnPhase),
                PendingPurchaseFieldId = dto.PendingPurchaseFieldId
            },
            ChanceDeck = CardDeck.Restore(dto.ChanceDeckCardIds),
            SurpriseDeck = CardDeck.Restore(dto.SurpriseDeckCardIds),
            MaxTurns = dto.MaxTurns,
            CurrentRound = dto.CurrentRound,
            Version = dto.Version
        };
    }

    private static void ApplyFieldStates(Board board, IReadOnlyList<FieldStateWireDto> states)
    {
        foreach (var s in states)
        {
            if (board.Fields.ElementAtOrDefault(s.FieldId) is not PropertyField property)
                continue;

            property.OwnerId = s.OwnerId;
            property.IsMortgaged = s.IsMortgaged;
            if (property is CityField city)
                city.HouseCount = s.HouseCount;
        }
    }

    private static Player ToPlayer(PlayerWireDto dto)
    {
        var player = new Player(dto.PlayerId, dto.Name, dto.Money, dto.Color);
        player.MoveTo(dto.Position);
        player.IsInJail = dto.IsInJail;
        player.JailTurnsSpent = dto.JailTurnsSpent;
        player.ConsecutiveDoubles = dto.ConsecutiveDoubles;
        if (dto.IsBankrupt)
            player.MarkBankrupt();

        if (dto.HasChanceGetOutOfJailCard is int chanceId)
            player.HeldGetOutOfJailCards.Add((CardDeckType.ChanseCardDeck, chanceId));
        if (dto.HasSurpriseGetOutOfJailCard is int surpriseId)
            player.HeldGetOutOfJailCards.Add((CardDeckType.SurpriseCardDeck, surpriseId));

        return player;
    }
}