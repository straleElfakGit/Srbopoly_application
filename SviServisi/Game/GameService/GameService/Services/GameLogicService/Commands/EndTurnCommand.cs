using GameService.Model.Enums;
using GameService.Services.GameLogicService.Commands.Helpers;

namespace GameService.Services.GameLogicService.Commands;

public record EndTurnCommand(int PlayerId) : ICommand
{
    public ICommand WithPlayerId(int playerId) => this with { PlayerId = playerId };

    public CommandExecutable IsExecutable(TurnContext context)
    {
        var validation = this.ValidatePlayerAndPhase(context, TurnPhase.TurnActions);
        if(!validation.Success)
            return validation;

        var turn = context.GameState.CurrentTurn;
        if (turn.PendingTrade is not null)
            return CommandExecutable.No("Cannot end turn while a trade is pending");

        return CommandExecutable.Yes();
    }

    public HandlerOutcome Execute(TurnContext context)
    {
        var turn = context.GameState.CurrentTurn;
        turn.Phase = TurnPhase.TurnEnded;
        return HandlerOutcome.Ok();
    }

}