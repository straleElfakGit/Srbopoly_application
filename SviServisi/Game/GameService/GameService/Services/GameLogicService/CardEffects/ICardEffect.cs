namespace GameService.Services.GameLogicService.CardEffects;

using GameService.Services.GameLogicService;
using GameService.Model;

public interface ICardEffect
{
    void Apply(TurnContext context, Player player);
}