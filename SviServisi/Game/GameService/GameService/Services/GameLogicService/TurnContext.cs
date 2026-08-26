using GameService.Model;
using GameService.Model.Fields;
using GameService.Services.GameLogicService.PaymentLogic;
using GameService.Model.CardCatalog;
using GameService.Model.Enums;

namespace GameService.Services.GameLogicService;

public class TurnContext
{
    public GameState GameState { get; }
    private readonly ICardCatalog _cardCatalog;
    private readonly List<IGameEvent> _events = new();

    public TurnContext(GameState gameState, ICardCatalog cardCatalog)
    {
        GameState = gameState;
        _cardCatalog = cardCatalog;
    }


    public Player CurrentPlayer => GameState.Players[GameState.CurrentPlayerIndex];
    public Board Board => GameState.Board;
    public IPayer Bank => PaymentLogic.Bank.Instance;


    #region Mutator Methods

    #region Fundamental Methods

    public void TransferMoney(IPayer from, IPayer to, int amount, MoneyTransferReason reason)
    {
        from.PayMoney(amount);
        to.ReceiveMoney(amount);
        RaiseEvent(new MoneyTransferEvent(from.Id, to.Id, amount, reason));

        if (from is Player payer && payer.IsBankrupt)
            SetPlayerBankrupt(payer);
    }

    public void MovePlayer(Player player, int newPosition, bool triggerLanding = true, bool checkPassedGo = true)
    {
        bool passedGo = checkPassedGo && newPosition < player.Position;
        player.MoveTo(newPosition);
        RaiseEvent(new PlayerMovedEvent(player.Id, newPosition));
        
        if (passedGo)
            TransferMoney(Bank, player, 200, MoneyTransferReason.PassedGo);
        
        var field = Board.Fields[newPosition];
        if(triggerLanding)
            Board.Fields[newPosition].LandingStrategy.OnLand(this, player, field);   
    }

    public void SetPlayerBankrupt(Player player)
    {
        player.MarkBankrupt();

        foreach (var property in Board.Fields.OfType<PropertyField>().Where(f => f.OwnerId == player.Id))
        {
            property.OwnerId = null;
            property.IsMortgaged = false;
            if (property is CityField city)
            {
                city.HouseCount = 0;
                RaiseEvent(new HousesRemovedEvent(property.Id));
            }
            RaiseEvent(new PropertyReturnedToBankEvent(property.Id));
        }

        RaiseEvent(new PlayerBankruptEvent(player.Id));

        var activePlayers = GameState.Players.Where(p => !p.IsBankrupt).ToList();

        if (activePlayers.Count == 1)
        {
            GameState.CurrentTurn.Phase = TurnPhase.GameOver;
            RaiseEvent(new GameEndedEvent(activePlayers[0].Id, GameEndReason.LastPlayerStanding));
            return;
        }

        if (GameState.CurrentTurn.PlayerId == player.Id)
            GameState.CurrentTurn.Phase = TurnPhase.TurnEnded;
    }

    public void DrawCard(Player player, CardDeckType deckType)
    {
        var deck = deckType == CardDeckType.ChanseCardDeck ? GameState.ChanceDeck : GameState.SurpriseDeck;
        var cardId = deck.Draw();
        var card = _cardCatalog.GetCard(deckType, cardId);

        RaiseEvent(new CardDrawnEvent(cardId, deckType));
        card.Effect.Apply(this, player);

        if (card.Keepable)
            player.HeldGetOutOfJailCards.Add((deckType, cardId));
        else 
            deck.Return(cardId);
    }

    #endregion

    #region Jail Methods

    public void SendToJail(Player player)
    {
        player.MoveTo(Board.JailPosition);
        player.IsInJail = true;
        player.ConsecutiveDoubles = 0;

        GameState.CurrentTurn.Phase = TurnPhase.TurnEnded;

        RaiseEvent(new PlayerMovedEvent(player.Id, Board.JailPosition));
        RaiseEvent(new PlayerSentToJailEvent(player.Id));
    }

    public void ReleaseFromJail(Player player)
    {
        player.IsInJail = false;
        player.JailTurnsSpent = 0;
        RaiseEvent(new PlayerReleasedFromJailEvent(player.Id));
    }

    public void UseGetOutOfJailFreeCard(Player player, CardDeckType deckType)
    {
        var held = player.HeldGetOutOfJailCards.FirstOrDefault(c => c.DeckType == deckType);
        if (held == default)
            throw new InvalidOperationException("Igrač ne poseduje ovu kartu.");

        player.HeldGetOutOfJailCards.Remove(held);
        player.IsInJail = false;

        var deck = deckType == CardDeckType.ChanseCardDeck ? GameState.ChanceDeck : GameState.SurpriseDeck;
        deck.Return(held.CardId);

        RaiseEvent(new GetOutOfJailFreeCardUsedEvent(player.Id, deckType));
    }

    #endregion

    #region Property Methods

    public void ChangeOwnership(PropertyField property, Player newOwner)
    {
        property.OwnerId = newOwner.Id;
        RaiseEvent(new PropertyBoughtEvent(property.Id, newOwner.Id, property.Price));
    }    

    public void OfferPropertyForPurchase(PropertyField property)
    {
        GameState.CurrentTurn.PendingPurchaseFieldId = property.Id;
        GameState.CurrentTurn.Phase = TurnPhase.AwaitingPropertyDecision;
        RaiseEvent(new PropertyPurchaseOfferedEvent(property.Id, property.Price));
    }

    public void PayRent(Player payer, PropertyField property)
    {
        if(property.OwnerId == null)
            return;
        var owner = GetPlayer(property.OwnerId.Value);
        var rent = property.CalculateRent(GameState);
        if(rent != 0)
            TransferMoney(payer, owner, rent, MoneyTransferReason.RentPayment);
    }

    public void BuildHouse(CityField property, Player owner)
    {
        if (property.OwnerId != owner.Id)
            throw new InvalidOperationException("Igrač ne poseduje ovu nekretninu.");
        if (property.IsMortgaged)
            throw new InvalidOperationException("Ne može se graditi na založenoj nekretnini.");
        if (property.HouseCount >= 5)
            throw new InvalidOperationException("Nekretnina već ima hotel.");
        if (!Board.OwnsAllInGroup(owner.Id, property.Group))
            throw new InvalidOperationException("Igrač ne poseduje ceo set.");
        if (!IsEvenBuildAllowed(property))
            throw new InvalidOperationException("Kuće se moraju graditi ravnomerno po setu.");

        TransferMoney(owner, Bank, property.HousePrice, MoneyTransferReason.HousePurchase);
        property.HouseCount++;
        RaiseEvent(new HouseBuiltEvent(property.Id, property.HouseCount));
    }

    public void SellHouse(CityField property, Player owner)
    {
        if (property.OwnerId != owner.Id)
            throw new InvalidOperationException("Igrač ne poseduje ovu nekretninu.");
        if (property.HouseCount <= 0)
            throw new InvalidOperationException("Nema kuća za prodaju.");
        if (!IsEvenSellAllowed(property))
            throw new InvalidOperationException("Kuće se moraju prodavati ravnomerno po setu.");

        property.HouseCount--;
        TransferMoney(Bank, owner, property.HousePrice / 2, MoneyTransferReason.HouseSale);
        RaiseEvent(new HouseSoldEvent(property.Id, property.HouseCount));
    }

    public void MortgageProperty(PropertyField property, Player owner)
    {
        if (property.OwnerId != owner.Id)
            throw new InvalidOperationException("Igrač ne poseduje ovu nekretninu.");
        if (property.IsMortgaged)
            throw new InvalidOperationException("Nekretnina je već pod hipotekom.");
        if (property is CityField city && city.HouseCount > 0)
            throw new InvalidOperationException("Prodajte kuće pre hipoteke.");

        property.IsMortgaged = true;
        TransferMoney(Bank, owner, property.MortgageValue, MoneyTransferReason.MortgageProceeds);
        RaiseEvent(new PropertyMortgagedEvent(property.Id));
    }

    public void UnmortgageProperty(PropertyField property, Player owner)
    {
        if (property.OwnerId != owner.Id)
            throw new InvalidOperationException("Igrač ne poseduje ovu nekretninu.");
        if (!property.IsMortgaged)
            throw new InvalidOperationException("Nekretnina nije pod hipotekom.");

        TransferMoney(owner, Bank, property.UnmortgageCost, MoneyTransferReason.UnmortgagePayment);
        property.IsMortgaged = false;
        RaiseEvent(new PropertyUnmortgagedEvent(property.Id));
    }

    #endregion

    #region Trade Methods

    public void ProposeTrade(Player proposer, Player recipient, TradeOffer offer)
    {
        var trade = new PendingTrade(
            Id: Guid.NewGuid(),
            ProposerId: proposer.Id,
            RecipientId: recipient.Id,
            OfferedPropertyIds: offer.OfferedPropertyIds,
            OfferedMoney: offer.OfferedMoney,
            RequestedPropertyIds: offer.RequestedPropertyIds,
            RequestedMoney: offer.RequestedMoney);

        GameState.CurrentTurn.PendingTrade = trade;
        RaiseEvent(new TradeProposedEvent(trade.Id, trade.ProposerId, trade.RecipientId));
    }

    public void ExecuteTrade(PendingTrade trade)
    {
        var proposer = GetPlayer(trade.ProposerId);
        var recipient = GetPlayer(trade.RecipientId);

        foreach (var fieldId in trade.OfferedPropertyIds)
            ChangeOwnership((PropertyField)Board.Fields[fieldId], recipient);

        foreach (var fieldId in trade.RequestedPropertyIds)
            ChangeOwnership((PropertyField)Board.Fields[fieldId], proposer);

        if (trade.OfferedMoney > 0)
            TransferMoney(proposer, recipient, trade.OfferedMoney, MoneyTransferReason.TradeSettlement);

        if (trade.RequestedMoney > 0)
            TransferMoney(recipient, proposer, trade.RequestedMoney, MoneyTransferReason.TradeSettlement);

        GameState.CurrentTurn.PendingTrade = null;
        RaiseEvent(new TradeAcceptedEvent(trade.Id));
    }

    public void RejectTrade(PendingTrade trade)
    {
        GameState.CurrentTurn.PendingTrade = null;
        RaiseEvent(new TradeRejectedEvent(trade.Id));
    }

    #endregion

    #endregion

    #region Evenst Handling
    public void RaiseEvent(IGameEvent evnt) => _events.Add(evnt);
    public IReadOnlyList<IGameEvent> ClearEvents()
    {
        var result = _events.ToList();
        _events.Clear();
        return result;
    }
    #endregion

    #region Private metodes
    private bool IsEvenBuildAllowed(CityField property)
    {
        var groupFields = Board.GetGroupFields(property.Group);
        int minHouses = groupFields.Min(f => f.HouseCount);
        return property.HouseCount == minHouses;
    }

    private bool IsEvenSellAllowed(CityField property)
    {
        var groupFields = Board.GetGroupFields(property.Group);
        int maxHouses = groupFields.Max(f => f.HouseCount);
        return property.HouseCount == maxHouses;
    }

    private Player GetPlayer(int playerId) =>
        GameState.Players.First(p => p.Id == playerId);

    #endregion
}