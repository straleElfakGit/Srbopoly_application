using System.Text.Json.Serialization;
using GameService.Services.GameLogicService;

namespace GameService.Serialization;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "eventType",
                  UnknownDerivedTypeHandling = JsonUnknownDerivedTypeHandling.FailSerialization)]
[JsonDerivedType(typeof(DiceRolledEvent), nameof(DiceRolledEvent))]
[JsonDerivedType(typeof(PlayerMovedEvent), nameof(PlayerMovedEvent))]
[JsonDerivedType(typeof(MoneyTransferEvent), nameof(MoneyTransferEvent))]
[JsonDerivedType(typeof(PlayerBankruptEvent), nameof(PlayerBankruptEvent))]
[JsonDerivedType(typeof(PlayerSentToJailEvent), nameof(PlayerSentToJailEvent))]
[JsonDerivedType(typeof(PlayerReleasedFromJailEvent), nameof(PlayerReleasedFromJailEvent))]
[JsonDerivedType(typeof(GetOutOfJailFreeCardUsedEvent), nameof(GetOutOfJailFreeCardUsedEvent))]
[JsonDerivedType(typeof(PropertyBoughtEvent), nameof(PropertyBoughtEvent))]
[JsonDerivedType(typeof(PropertyPurchaseOfferedEvent), nameof(PropertyPurchaseOfferedEvent))]
[JsonDerivedType(typeof(PropertyPurchaseDeclinedEvent), nameof(PropertyPurchaseDeclinedEvent))]
[JsonDerivedType(typeof(CardDrawnEvent), nameof(CardDrawnEvent))]
[JsonDerivedType(typeof(HouseBuiltEvent), nameof(HouseBuiltEvent))]
[JsonDerivedType(typeof(HouseSoldEvent), nameof(HouseSoldEvent))]
[JsonDerivedType(typeof(PropertyMortgagedEvent), nameof(PropertyMortgagedEvent))]
[JsonDerivedType(typeof(PropertyUnmortgagedEvent), nameof(PropertyUnmortgagedEvent))]
[JsonDerivedType(typeof(HousesRemovedEvent), nameof(HousesRemovedEvent))]
[JsonDerivedType(typeof(PropertyReturnedToBankEvent), nameof(PropertyReturnedToBankEvent))]
[JsonDerivedType(typeof(TurnEndedEvent), nameof(TurnEndedEvent))]
[JsonDerivedType(typeof(PlayerTurnStartedEvent), nameof(PlayerTurnStartedEvent))]
[JsonDerivedType(typeof(GameEndedEvent), nameof(GameEndedEvent))]
[JsonDerivedType(typeof(TradeProposedEvent), nameof(TradeProposedEvent))]
[JsonDerivedType(typeof(TradeAcceptedEvent), nameof(TradeAcceptedEvent))]
[JsonDerivedType(typeof(TradeRejectedEvent), nameof(TradeRejectedEvent))]
public partial interface IGameEvent { }