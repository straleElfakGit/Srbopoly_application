namespace GameService.Services.GameLogicService.Commands;

using GameService.Model.Enums;
using GameService.Model.Fields;
using GameService.Services.GameLogicService.Commands.Helpers;

public record MortgagePropertyCommand(int PlayerId, int FieldId) : ICommand
{
    public ICommand WithPlayerId(int playerId) => this with { PlayerId = playerId };

    public CommandExecutable IsExecutable(TurnContext context)
    {
        var validation = this.ValidatePlayerAndPhase(context, TurnPhase.TurnActions);
        if(!validation.Success)
            return validation;

        if (context.Board.Fields.ElementAtOrDefault(FieldId) is not PropertyField)
            return CommandExecutable.No("Invalid property field");

        return CommandExecutable.Yes();
    }

    public HandlerOutcome Execute(TurnContext context)
    {
        if (context.Board.Fields.ElementAtOrDefault(FieldId) is not PropertyField property)
            return HandlerOutcome.Fail("Invalid property field");

        try
        {
            context.MortgageProperty(property, context.CurrentPlayer);
        }
        catch (InvalidOperationException ex)
        {
            return HandlerOutcome.Fail(ex.Message);
        }

        return HandlerOutcome.Ok();
    }
}

public record UnmortgagePropertyCommand(int PlayerId, int FieldId) : ICommand
{
    public ICommand WithPlayerId(int playerId) => this with { PlayerId = playerId };

    public CommandExecutable IsExecutable(TurnContext context)
    {
        var validation = this.ValidatePlayerAndPhase(context, TurnPhase.TurnActions);
        if(!validation.Success)
            return validation;

        if (context.Board.Fields.ElementAtOrDefault(FieldId) is not PropertyField)
            return CommandExecutable.No("Invalid property field");

        return CommandExecutable.Yes();
    }

    public HandlerOutcome Execute(TurnContext context)
    {
        if (context.Board.Fields.ElementAtOrDefault(FieldId) is not PropertyField property)
            return HandlerOutcome.Fail("Invalid property field");

        if (context.CurrentPlayer.Money < property.UnmortgageCost)
            return HandlerOutcome.Fail("Not enough money to unmortgage this property");

        try
        {
            context.UnmortgageProperty(property, context.CurrentPlayer);
        }
        catch (InvalidOperationException ex)
        {
            return HandlerOutcome.Fail(ex.Message);
        }

        return HandlerOutcome.Ok();
    }
}
