namespace GameService.Services.GameBuilderService;

using GameService.Model;
using GameService.Model.CardCatalog;
using GameService.Services.GameLogicService.Commands;

public interface IGameFactory
{
    Game Create(GameState state);
}

public class GameFactory : IGameFactory
{
    private readonly ICardCatalog _cardCatalog;

    public GameFactory(ICardCatalog cardCatalog) => _cardCatalog = cardCatalog;

    public Game Create(GameState state) => new Game(state, _cardCatalog);
}