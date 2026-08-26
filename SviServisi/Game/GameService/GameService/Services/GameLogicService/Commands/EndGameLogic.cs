namespace GameService.Services.GameLogicService.Commands;

using GameService.Model.Enums;
using GameService.Model;
using GameService.Model.Fields;

partial class Game
{
    private void EndGame(int winnerId, TurnContext context, GameEndReason reason)
    {
        _state.CurrentTurn.Phase = TurnPhase.GameOver;
        context.RaiseEvent(new GameEndedEvent(winnerId, reason));
    }

    private int DetermineWinnerByWealth()
    {
        var winner = _state.Players
            .Where(p => !p.IsBankrupt)
            .OrderByDescending(p => Calculate(p, _state.Board))
            .First();

        return winner.Id;
    }

    private int Calculate(Player player, Board board)
    {
        var propertyValue = board.Fields
            .OfType<PropertyField>()
            .Where(f => f.OwnerId == player.Id)
            .Sum(f => PropertyLiquidationValue(f));

        return player.Money + propertyValue;
    }

    private int PropertyLiquidationValue(PropertyField field)
    {
        if (field.IsMortgaged)
            return field.MortgageValue;

        var baseValue = field.Price;
        var houseValue = field is CityField city ? city.HouseCount * (city.HousePrice / 2) : 0;
        return baseValue + houseValue;
    }
}