using GameService.Model.Enums;
using GameService.Services.GameLogicService.Commands.Helpers;

namespace GameService.Services.GameLogicService.Commands;

public record UseGetOutOfJailFreeCardCommand(int PlayerId, CardDeckType DeckType) : ICommand
{
    public ICommand WithPlayerId(int playerId) => this with { PlayerId = playerId };

    public CommandExecutable IsExecutable(TurnContext context)
    {
        var validation = this.ValidatePlayerAndPhase(context, TurnPhase.AwaitingRoll);
        if(!validation.Success)
            return validation;

        var player = context.CurrentPlayer;

        if (!player.IsInJail)
            return CommandExecutable.No("Player is not in jail");

        return CommandExecutable.Yes();
    }

    public HandlerOutcome Execute(TurnContext context)
    {
        var player = context.CurrentPlayer;

        if (!player.IsInJail)
            return HandlerOutcome.Fail("Player is not in jail");
            
        try
        {
            context.UseGetOutOfJailFreeCard(player, DeckType);
        }
        catch (InvalidOperationException ex)
        {
            return HandlerOutcome.Fail(ex.Message);
        }

        return HandlerOutcome.Ok();
    }
}