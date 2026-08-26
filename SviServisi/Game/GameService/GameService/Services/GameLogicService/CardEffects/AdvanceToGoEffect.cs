namespace GameService.Services.GameLogicService.CardEffects;

using GameService.Model;
using GameService.Services.GameLogicService;

public class AdvanceToGoEffect() : ICardEffect
{
    public void Apply(TurnContext context, Player player) => context.MovePlayer(player, 0);

    void ICardEffect.Apply(TurnContext context, Player player)
    {
        Apply(context, player);
    }
}