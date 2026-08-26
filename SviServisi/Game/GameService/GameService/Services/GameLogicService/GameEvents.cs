using GameService.Model.Enums;

namespace GameService.Services.GameLogicService;

public partial interface IGameEvent {}


public record DiceRolledEvent(int PlayerId, int Die1, int Die2) : IGameEvent;


public record PlayerMovedEvent(int PlayerId, int NewPosition) : IGameEvent;
public record MoneyTransferEvent(int FromId, int ToId, int Amount, MoneyTransferReason Reason) : IGameEvent;
public record PlayerBankruptEvent(int PlayerId) : IGameEvent;
public record PlayerSentToJailEvent(int PlayerId) : IGameEvent;
public record PlayerReleasedFromJailEvent(int PlayerId) : IGameEvent;
public record GetOutOfJailFreeCardUsedEvent(int PlayerId, CardDeckType DeckType) : IGameEvent;


public record PropertyBoughtEvent(int FieldId, int OwnerId, int PricePaid) : IGameEvent;
public record PropertyPurchaseOfferedEvent(int PropertyId, int PropertyPrice) : IGameEvent;
public record PropertyPurchaseDeclinedEvent(int PropertyId) : IGameEvent;


public record CardDrawnEvent(int CardId, CardDeckType DeckType) : IGameEvent;


public record HouseBuiltEvent(int FieldId, int NewHouseCount) : IGameEvent;
public record HouseSoldEvent(int FieldId, int NewHouseCount) : IGameEvent;
public record PropertyMortgagedEvent(int FieldId) : IGameEvent;
public record PropertyUnmortgagedEvent(int FieldId) : IGameEvent;


public record HousesRemovedEvent(int PropertyId) : IGameEvent;
public record PropertyReturnedToBankEvent(int PropertyId) : IGameEvent;


public record TurnEndedEvent(int PlayerId) : IGameEvent;
public record PlayerTurnStartedEvent(int PlayerId) : IGameEvent;
public record GameEndedEvent(int WinnerPlayerId, GameEndReason Reason) : IGameEvent;


public record TradeProposedEvent(Guid TradeId, int ProposerId, int RecipientId) : IGameEvent;
public record TradeAcceptedEvent(Guid TradeId) : IGameEvent;
public record TradeRejectedEvent(Guid TradeId) : IGameEvent;