using GameService.Model;
using GameService.Model.Enums;
using GameService.Services.GameLogicService.Commands.Helpers;

namespace GameService.Services.GameLogicService.Commands;

public record RollDiceCommand(int PlayerId) : ICommand
{
    public ICommand WithPlayerId(int playerId) => this with { PlayerId = playerId };

    public CommandExecutable IsExecutable(TurnContext context)
    {
        return this.ValidatePlayerAndPhase(context, TurnPhase.AwaitingRoll);
    }

    public HandlerOutcome Execute(TurnContext context)
    {
        var player = context.CurrentPlayer;
        var roll = DiceRoll.Random();
        context.GameState.LastDiceRoll = roll;
        context.RaiseEvent(new DiceRolledEvent(PlayerId, roll.Die1, roll.Die2));

        if (player.IsInJail)
            return TurnMovementHelper.HandleJailRoll(player, roll, context);

        player.ConsecutiveDoubles = roll.IsDouble ? player.ConsecutiveDoubles + 1 : 0;

        if (player.ConsecutiveDoubles == 3)
        {
            context.SendToJail(player);
            return HandlerOutcome.Ok();
        }

        TurnMovementHelper.MoveAndResolvePhase(player, roll, context);
        return HandlerOutcome.Ok();
    }
}