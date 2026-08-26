using GameService.Model.Enums;
using GameService.Model.Fields;
using GameService.Services.GameLogicService.Commands.Helpers;

namespace GameService.Services.GameLogicService.Commands;

public record BuildHouseCommand(int PlayerId, int FieldId) : ICommand
{
    public ICommand WithPlayerId(int playerId) => this with { PlayerId = playerId };

    public CommandExecutable IsExecutable(TurnContext context)
    {
        var validation = this.ValidatePlayerAndPhase(context, TurnPhase.TurnActions);
        if(!validation.Success)
            return validation;

        if (context.Board.Fields.ElementAtOrDefault(FieldId) is not CityField)
            return CommandExecutable.No("Invalid city field");

        return CommandExecutable.Yes();
    }

    public HandlerOutcome Execute(TurnContext context)
    {
        if (context.Board.Fields.ElementAtOrDefault(FieldId) is not CityField property)
            return HandlerOutcome.Fail("Invalid city field");
        if (context.CurrentPlayer.Money < property.HousePrice)
            return HandlerOutcome.Fail("Not enough money to build a house");
        try
        {
            context.BuildHouse(property, context.CurrentPlayer);
        }
        catch (InvalidOperationException ex)
        {
            return HandlerOutcome.Fail(ex.Message);
        }

        return HandlerOutcome.Ok();  
    }
}

public record SellHouseCommand(int PlayerId, int FieldId) : ICommand
{
    public ICommand WithPlayerId(int playerId) => this with { PlayerId = playerId };

    public CommandExecutable IsExecutable(TurnContext context)
    {
        var validation = this.ValidatePlayerAndPhase(context, TurnPhase.TurnActions);
        if(!validation.Success)
            return validation;

        if (context.Board.Fields.ElementAtOrDefault(FieldId) is not CityField)
            return CommandExecutable.No("Invalid city field");

        return CommandExecutable.Yes();
    }

    public HandlerOutcome Execute(TurnContext context)
    {
        if (context.Board.Fields.ElementAtOrDefault(FieldId) is not CityField property)
            return HandlerOutcome.Fail("Invalid city field");

        try
        {
            context.SellHouse(property, context.CurrentPlayer);
        }
        catch (InvalidOperationException ex)
        {
            return HandlerOutcome.Fail(ex.Message);
        }

        return HandlerOutcome.Ok();
    }
}