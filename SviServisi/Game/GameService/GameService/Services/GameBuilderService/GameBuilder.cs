
using GameService.Model.Enums;
using GameService.Model;
using GameService.Model.CardCatalog;
using Srbopoly.Contracts;

namespace GameService.Services.GameBuilderService;

public class GameBuilder : IGameBuilder
{
    private readonly ICardCatalog _cardCatalog;

    private Board? _board;
    private int _numberOfPlayers;
    private int _startingMoney = 1500;
    private int _maxTurns;
    private CardDeck? _chanceDeck;
    private CardDeck? _surpriseDeck;
    
    private IReadOnlyList<GameParticipant>? _participants;

    public GameBuilder(ICardCatalog cardCatalog)
    {
        _cardCatalog = cardCatalog;
    }

    public IGameBuilder Reset()
    {
        _board = null;
        _numberOfPlayers = 0;
        _startingMoney = 1500;
        _maxTurns = 0;
        _chanceDeck = null;
        _surpriseDeck = null;
        return this;
    }

    public IGameBuilder SetBoard(BoardType boardType)
    {
        _board = boardType switch
        {
            BoardType.Standard => BoardFactory.CreateStandard(),
            _ => throw new NotSupportedException($"Unsupported board type: {boardType}")
        };
        return this;
    }

    public IGameBuilder CreateDecks()
    {
        _chanceDeck = new CardDeck(_cardCatalog.GetCardIds(CardDeckType.ChanseCardDeck));
        _surpriseDeck = new CardDeck(_cardCatalog.GetCardIds(CardDeckType.SurpriseCardDeck));
        return this;
    }

    public IGameBuilder SetPlayers(IReadOnlyList<GameParticipant> participants)
    {
        if (participants.Count is < 2 or > 5)
            throw new ArgumentOutOfRangeException(nameof(participants), "Monopoly podržava 2-5 igrača.");
        _participants = participants;
        return this;
    }

    public IGameBuilder SetMaxNumberOfTurns(int maxTurns)
    {
        if (maxTurns <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxTurns));
        _maxTurns = maxTurns;
        return this;
    }

    public IGameBuilder SetStartingMoney(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));
        _startingMoney = amount;
        return this;
    }

    public GameState Build()
    {
        if (_board is null)
            throw new InvalidOperationException("Tabla mora biti postavljena pre Build().");
        if (_chanceDeck is null || _surpriseDeck is null)
            throw new InvalidOperationException("Špilovi moraju biti napravljeni pre Build().");
        if (_numberOfPlayers == 0)
            throw new InvalidOperationException("Broj igrača mora biti postavljen pre Build().");

        var players = _participants!
            .OrderBy(p => p.TurnOrder)
            .Select(p => new Player(p.UserId, p.Username, _startingMoney, p.Color))
            .ToList();

        return new GameState
        {
            Board = _board,
            Players = players,
            CurrentPlayerIndex = 0,
            CurrentTurn = new ActiveTurnState { PlayerId = players[0].Id },
            ChanceDeck = _chanceDeck,
            SurpriseDeck = _surpriseDeck,
            MaxTurns = _maxTurns
        };
    }
}