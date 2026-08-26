using GameService.Model.Enums;
using GameService.Model.Fields;
using GameService.Services.GameLogicService.Commands.Helpers;

namespace GameService.Services.GameLogicService.Commands;

public record BuyPropertyCommand(int PlayerId) : ICommand
{
    public ICommand WithPlayerId(int playerId) => this with { PlayerId = playerId };

    public CommandExecutable IsExecutable(TurnContext context)
    {
        return this.ValidatePlayerAndPhase(context, TurnPhase.AwaitingPropertyDecision);
    }

    public HandlerOutcome Execute(TurnContext context)
    {
        var turn = context.GameState.CurrentTurn;
        var property = (PropertyField)context.Board.Fields[turn.PendingPurchaseFieldId!.Value];
        var player = context.CurrentPlayer;

        if (player.Money < property.Price)
            return HandlerOutcome.Fail("Not enough money to buy this property");

        context.TransferMoney(player, context.Bank, property.Price, MoneyTransferReason.PropertyPurchase);
        context.ChangeOwnership(property, player);

        turn.PendingPurchaseFieldId = null;
        turn.Phase = TurnPhase.TurnActions;

        return HandlerOutcome.Ok();
    }
}

public record DeclineBuyCommand(int PlayerId) : ICommand
{
    public ICommand WithPlayerId(int playerId) => this with { PlayerId = playerId };

    public CommandExecutable IsExecutable(TurnContext context)
    {
        return this.ValidatePlayerAndPhase(context, TurnPhase.AwaitingPropertyDecision);
    }

    public HandlerOutcome Execute(TurnContext context)
    {
        var turn = context.GameState.CurrentTurn;
        var propertyId = turn.PendingPurchaseFieldId!.Value;
        context.RaiseEvent(new PropertyPurchaseDeclinedEvent(propertyId));

        turn.PendingPurchaseFieldId = null;
        turn.Phase = TurnPhase.TurnActions;

        return HandlerOutcome.Ok();   
    }
}