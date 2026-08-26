using GameService.Model;
using GameService.Model.Enums;

namespace GameService.Services.GameLogicService.Commands.Helpers;

public static class TurnContextGuards
{
    public static bool IsCurrentPlayer(this TurnContext context, int playerId) =>
        context.CurrentPlayer.Id == playerId;

    public static CommandExecutable ValidatePlayerAndPhase(this ICommand command, TurnContext context, TurnPhase requiredPhase)
    {
        if (!context.IsCurrentPlayer(command.PlayerId))
            return CommandExecutable.No("Not your turn");

        var phase = context.GameState.CurrentTurn.Phase;
        if (phase != requiredPhase)
            return CommandExecutable.No($"Cannot execute command: {command.GetType().Name} in phase {phase}");

        return CommandExecutable.Yes();
    }

    public static CommandExecutable ValidatePendingTradeRecipient(this ICommand command, TurnContext context, out PendingTrade? trade)
    {
        trade = context.GameState.CurrentTurn.PendingTrade;

        if (trade is null)
            return CommandExecutable.No("No pending trade");

        if (trade.RecipientId != command.PlayerId)
            return CommandExecutable.No("This trade wasn't offered to you");

        return CommandExecutable.Yes();
    }
}