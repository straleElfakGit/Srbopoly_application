namespace GameService.Services.GameLogicService.Commands;

using GameService.Model.Enums;
using GameService.Services.GameLogicService.Commands.Helpers;

public record ProposeTradeCommand(int PlayerId, int TargetPlayerId, TradeOffer Offer) : ICommand
{
    public ICommand WithPlayerId(int playerId) => this with { PlayerId = playerId };

    public CommandExecutable IsExecutable(TurnContext context)
    {
        var baseCheck = this.ValidatePlayerAndPhase(context, TurnPhase.TurnActions);
        if (!baseCheck.Success)
            return baseCheck;

        if (context.GameState.CurrentTurn.PendingTrade is not null)
            return CommandExecutable.No("A trade is already pending");

        if (TargetPlayerId == PlayerId)
            return CommandExecutable.No("Cannot trade with yourself");

        var target = context.GameState.Players.FirstOrDefault(p => p.Id == TargetPlayerId);
        if (target is null || target.IsBankrupt)
            return CommandExecutable.No("Invalid trade target");

        if (Offer.OfferedMoney < 0 || Offer.RequestedMoney < 0)
            return CommandExecutable.No("Trade amounts cannot be negative");

        var proposer = context.CurrentPlayer;

        if (!TradeValidationHelper.TryGetOwnedProperties(Offer.OfferedPropertyIds, proposer.Id, context, out var offeredError))
            return CommandExecutable.No(offeredError!);

        if (!TradeValidationHelper.TryGetOwnedProperties(Offer.RequestedPropertyIds, target.Id, context, out var requestedError))
            return CommandExecutable.No(requestedError!);

        if (proposer.Money < Offer.OfferedMoney)
            return CommandExecutable.No("Not enough money to propose this offer");

        return CommandExecutable.Yes();
    }

    public HandlerOutcome Execute(TurnContext context)
    {
        var proposer = context.CurrentPlayer;
        var target = context.GameState.Players.First(p => p.Id == TargetPlayerId);

        context.ProposeTrade(proposer, target, Offer);
        return HandlerOutcome.Ok();
    }
}

public record AcceptTradeCommand(int PlayerId) : ICommand
{
    public ICommand WithPlayerId(int playerId) => this with { PlayerId = playerId };

    public CommandExecutable IsExecutable(TurnContext context)
    {
        var baseCheck = this.ValidatePendingTradeRecipient(context, out var trade);
        if (!baseCheck.Success)
            return baseCheck;

        if (!TradeValidationHelper.TryGetOwnedProperties(trade!.OfferedPropertyIds, trade.ProposerId, context, out var offeredError))
            return CommandExecutable.No($"Trade no longer valid: {offeredError}");

        if (!TradeValidationHelper.TryGetOwnedProperties(trade.RequestedPropertyIds, trade.RecipientId, context, out var requestedError))
            return CommandExecutable.No($"Trade no longer valid: {requestedError}");

        var proposer = context.GameState.Players.First(p => p.Id == trade.ProposerId);
        var recipient = context.GameState.Players.First(p => p.Id == trade.RecipientId);

        if (proposer.Money < trade.OfferedMoney)
            return CommandExecutable.No("Proposer no longer has enough money");

        if (recipient.Money < trade.RequestedMoney)
            return CommandExecutable.No("You no longer have enough money");

        return CommandExecutable.Yes();
    }

    public HandlerOutcome Execute(TurnContext context)
    {
        var trade = context.GameState.CurrentTurn.PendingTrade!;
        context.ExecuteTrade(trade);
        return HandlerOutcome.Ok();
    }
}

public record RejectTradeCommand(int PlayerId) : ICommand
{
    public ICommand WithPlayerId(int playerId) => this with { PlayerId = playerId };

    public CommandExecutable IsExecutable(TurnContext context) =>
        this.ValidatePendingTradeRecipient(context, out _);

    public HandlerOutcome Execute(TurnContext context)
    {
        var trade = context.GameState.CurrentTurn.PendingTrade!;
        context.RejectTrade(trade);
        return HandlerOutcome.Ok();
    }
}