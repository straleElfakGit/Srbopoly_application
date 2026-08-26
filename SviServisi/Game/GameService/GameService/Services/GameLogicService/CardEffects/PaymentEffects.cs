namespace GameService.Services.GameLogicService.CardEffects;

using GameService.Model;
using GameService.Model.Enums;


public class ReceiveMoneyEffect : ICardEffect
{
    private readonly int _amount;
    public ReceiveMoneyEffect(int amount) => _amount = amount;

    public void Apply(TurnContext context, Player player)
        => context.TransferMoney(context.Bank, player, _amount, MoneyTransferReason.CardBonus);
}

public class PayMoneyEffect : ICardEffect
{
    private readonly int _amount;
    public PayMoneyEffect(int amount) => _amount = amount;

    public void Apply(TurnContext context, Player player)
        => context.TransferMoney(player, context.Bank, _amount, MoneyTransferReason.CardPenalty);
}

public class PayEachPlayerEffect : ICardEffect
{
    private readonly int _amountPerPlayer;
    public PayEachPlayerEffect(int amountPerPlayer) => _amountPerPlayer = amountPerPlayer;

    public void Apply(TurnContext context, Player player)
    {
        foreach (var other in context.GameState.Players.Where(p => p.Id != player.Id && !p.IsBankrupt).ToList())
        {
            if (player.IsBankrupt) 
                break;
            context.TransferMoney(player, other, _amountPerPlayer, MoneyTransferReason.CardPlayerTransfer);
        }
    }
}

public class CollectFromEachPlayerEffect : ICardEffect
{
    private readonly int _amountPerPlayer;
    public CollectFromEachPlayerEffect(int amountPerPlayer) => _amountPerPlayer = amountPerPlayer;

    public void Apply(TurnContext context, Player player)
    {
        foreach (var other in context.GameState.Players.Where(p => p.Id != player.Id && !p.IsBankrupt).ToList())
            context.TransferMoney(other, player, _amountPerPlayer, MoneyTransferReason.CardPlayerTransfer);
    }
}