namespace GameService.Controllers;

using GameService.Services.GameBuilderService;
using GameService.Services.GameSessionService;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/games")]
public class GamesController : ControllerBase
{
    private readonly GameCreator _gameCreator;
    private readonly IGameBuilder _gameBuilder;
    private readonly IGameSessionManager _sessionManager;

    public GamesController(GameCreator gameCreator, IGameBuilder gameBuilder, IGameSessionManager sessionManager)
    {
        _gameCreator = gameCreator;
        _gameBuilder = gameBuilder;
        _sessionManager = sessionManager;
    }

    /*[HttpPost]
    public ActionResult<Guid> CreateGame([FromBody] CreateGameRequest request)
    {
        var state = _gameCreator.CreateStandardGame(request.NumberOfPlayers, _gameBuilder, request.MaxTurns);
        var session = _sessionManager.CreateSession(state);
        return CreatedAtAction(nameof(CreateGame), new { gameId = session.GameId }, session.GameId);
    }*/
}

public record CreateGameRequest(int NumberOfPlayers, int MaxTurns = 50);