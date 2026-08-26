namespace Backend.Persistence.Controllers;

using Microsoft.AspNetCore.Mvc;
using Backend.Repository;
using Backend.Persistence.Mappers;
using Srbopoly.Contracts;

[ApiController]
[Route("api/games")]
public class GameStateController : ControllerBase
{
    private readonly IGameRepository _repository;

    public GameStateController(IGameRepository repository)
    {
        _repository = repository;
    }

    [HttpGet("{gameId}/state")]
    public async Task<ActionResult<GameStateWireDto>> GetState(Guid gameId)
    {
        var entity = await _repository.GetByIdAsync(gameId);
        if (entity is null)
            return NotFound();

        var dto = GameStateMapper.ToDto(entity);
        return Ok(dto);
    }
}