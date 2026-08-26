namespace GameService.Model;

using GameService.Model.CardCatalog;

public class GameState
{
    public required Board Board { get; init; }
    public required List<Player> Players { get; init; }
    public int CurrentPlayerIndex { get; set; }
    public required ActiveTurnState CurrentTurn { get; set; }
    public DiceRoll? LastDiceRoll { get; set; }

    public int MaxTurns { get; init; }
    public int CurrentRound { get; set; } = 0;

    public long Version { get; set; }

    public required CardDeck ChanceDeck { get; init; }
    public required CardDeck SurpriseDeck { get; init; }
}