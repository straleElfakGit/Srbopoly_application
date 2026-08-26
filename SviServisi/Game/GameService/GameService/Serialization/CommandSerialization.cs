using System.Text.Json.Serialization;
using GameService.Services.GameLogicService.Commands;

namespace GameService.Serialization;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "commandType",
                  UnknownDerivedTypeHandling = JsonUnknownDerivedTypeHandling.FailSerialization)]
[JsonDerivedType(typeof(RollDiceCommand), nameof(RollDiceCommand))]
[JsonDerivedType(typeof(BuyPropertyCommand), nameof(BuyPropertyCommand))]
[JsonDerivedType(typeof(DeclineBuyCommand), nameof(DeclineBuyCommand))]
[JsonDerivedType(typeof(BuildHouseCommand), nameof(BuildHouseCommand))]
[JsonDerivedType(typeof(SellHouseCommand), nameof(SellHouseCommand))]
[JsonDerivedType(typeof(MortgagePropertyCommand), nameof(MortgagePropertyCommand))]
[JsonDerivedType(typeof(UnmortgagePropertyCommand), nameof(UnmortgagePropertyCommand))]
[JsonDerivedType(typeof(ProposeTradeCommand), nameof(ProposeTradeCommand))]
[JsonDerivedType(typeof(AcceptTradeCommand), nameof(AcceptTradeCommand))]
[JsonDerivedType(typeof(RejectTradeCommand), nameof(RejectTradeCommand))]
[JsonDerivedType(typeof(EndTurnCommand), nameof(EndTurnCommand))]
[JsonDerivedType(typeof(UseGetOutOfJailFreeCardCommand), nameof(UseGetOutOfJailFreeCardCommand))]
public partial interface ICommand { }