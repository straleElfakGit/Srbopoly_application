namespace GameService.Services.GameLogicService.FieldEffects;

using GameService.Model;
using GameService.Model.Fields;

public class PropertyLandingStrategy : ILandingStrategy
{
    public void OnLand(TurnContext context, Player player, Field field)
    {
        if (field is not PropertyField property)
            throw new InvalidOperationException(
                $"{nameof(PropertyLandingStrategy)} je pozvana za polje tipa {field.GetType().Name}, očekivano {nameof(PropertyField)}.");

        if (!property.IsOwned)
        {
            context.OfferPropertyForPurchase(property);
            return;
        }

        if (property.OwnerId == player.Id)
            return; 

        if (property.IsMortgaged)
            return; 

        context.PayRent(player, property);
    }
}