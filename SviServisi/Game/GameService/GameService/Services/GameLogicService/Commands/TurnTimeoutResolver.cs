namespace GameService.Services.GameLogicService.Commands;

using GameService.Model;
using GameService.Model.Enums;

public static class TurnTimeoutResolver
{
    public static ICommand? ResolveTimeoutCommand(GameState state)
    {
        var turn = state.CurrentTurn;

        if (turn.PendingTrade is not null)
            return new RejectTradeCommand(turn.PendingTrade.RecipientId);

        return turn.Phase switch
        {
            TurnPhase.AwaitingRoll => new RollDiceCommand(turn.PlayerId),
            TurnPhase.AwaitingPropertyDecision => new DeclineBuyCommand(turn.PlayerId),
            TurnPhase.TurnActions => new EndTurnCommand(turn.PlayerId),
            _ => null
        };
    }
}