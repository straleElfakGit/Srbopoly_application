namespace GameService.Services.GameLogicService.FieldEffects;

using GameService.Services.GameLogicService;
using GameService.Model;
using GameService.Model.Fields;

public interface ILandingStrategy
{
    void OnLand(TurnContext context, Player player, Field field);
}