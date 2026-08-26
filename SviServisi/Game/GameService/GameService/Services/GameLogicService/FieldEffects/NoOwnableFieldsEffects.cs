namespace GameService.Services.GameLogicService.FieldEffects;

using GameService.Model;
using GameService.Model.Enums;
using GameService.Model.Fields;

public class GoLandingStrategy : ILandingStrategy
{
    public void OnLand(TurnContext context, Player player, Field field) { }
}

public class TaxLandingStrategy : ILandingStrategy
{
    public void OnLand(TurnContext context, Player player, Field field)
    {
        if (field is not TaxField taxField)
            throw new InvalidOperationException(
                $"{nameof(TaxLandingStrategy)} je pozvana za polje tipa {field.GetType().Name}, očekivano {nameof(TaxField)}.");
        context.TransferMoney(player, context.Bank, taxField.Amount, MoneyTransferReason.TaxPayment);
    }
}

public class NoOpLandingStrategy : ILandingStrategy
{
    public void OnLand(TurnContext context, Player player, Field field) { }
}

public class GoToJailLandingStrategy : ILandingStrategy
{
    public void OnLand(TurnContext context, Player player, Field field)
        => context.SendToJail(player);
}

public class DrawCardLandingStrategy : ILandingStrategy
{
    public void OnLand(TurnContext context, Player player, Field field)
    {
        if (field is not CardField drawCardField)
            throw new InvalidOperationException(
                $"{nameof(DrawCardLandingStrategy)} je pozvana za polje tipa {field.GetType().Name}, očekivano {nameof(CardField)}.");
        context.DrawCard(player, drawCardField.DeckType);
    }
}