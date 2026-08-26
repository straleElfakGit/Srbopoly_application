namespace GameService.Services.GameLogicService.Commands.Helpers;

using GameService.Model;
using GameService.Model.Enums;
using GameService.Services.GameLogicService.Commands;

public static class TurnMovementHelper
{
    public static HandlerOutcome HandleJailRoll(Player player, DiceRoll roll, TurnContext context)
    {
        var turn = context.GameState.CurrentTurn;

        if (roll.IsDouble)
        {
            context.ReleaseFromJail(player);
            MoveAndResolvePhase(player, roll, context);
            return HandlerOutcome.Ok();
        }

        player.JailTurnsSpent++;

        if (player.JailTurnsSpent < 3)
        {
            turn.Phase = TurnPhase.TurnEnded;
            return HandlerOutcome.Ok();
        }

        context.TransferMoney(player, context.Bank, GameRules.JailExitFee, MoneyTransferReason.JailFeePayment);

        if (player.IsBankrupt)
            return HandlerOutcome.Ok();

        context.ReleaseFromJail(player);
        MoveAndResolvePhase(player, roll, context);
        return HandlerOutcome.Ok();
    }

    public static void MoveAndResolvePhase(Player player, DiceRoll roll, TurnContext context)
    {
        var turn = context.GameState.CurrentTurn;
        var phaseBefore = turn.Phase;

        var newPosition = (player.Position + roll.Total) % context.Board.Count;
        context.MovePlayer(player, newPosition);

        if (turn.Phase == phaseBefore)
            turn.Phase = TurnPhase.TurnActions;
    }
}