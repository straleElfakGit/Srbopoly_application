namespace GameService.Services.GameLogicService.CardEffects;

using GameService.Model;
using GameService.Model.Enums;
using GameService.Model.Fields;

public class GeneralRepairsEffect : ICardEffect
{
    private readonly int _perHouse;
    private readonly int _perHotel;
    public GeneralRepairsEffect(int perHouse, int perHotel)
    {
        _perHouse = perHouse;
        _perHotel = perHotel;
    }

    public void Apply(TurnContext context, Player player)
    {
        var cost = context.Board.Fields.OfType<CityField>()
            .Where(f => f.OwnerId == player.Id)
            .Sum(f => f.HouseCount == 5 ? _perHotel : f.HouseCount * _perHouse);

        if (cost > 0)
            context.TransferMoney(player, context.Bank, cost, MoneyTransferReason.PropertyRepairs);
    }
}