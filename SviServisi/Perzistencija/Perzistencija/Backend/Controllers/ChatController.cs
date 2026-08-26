using Srbopoly.Services.Messaging;
using Backend.Persistence.DTO;
using Microsoft.AspNetCore.Authorization;

namespace Backend.Persistence.Controllers;

[ApiController]
[Route("chat")]
[Authorize]
public class ChatController : ControllerBase
{
    private readonly IChatPublisher _chatPublisher;

    public ChatController(IChatPublisher chatPublisher)
    {
        _chatPublisher = chatPublisher;
    }

    [HttpPost("{gameId}")]
    public async Task<IActionResult> SendMessage(
        int gameId, 
        [FromBody] SendChatMessageRequest request)
    {
        if( string.IsNullOrWhiteSpace(request.Username) || 
            string.IsNullOrWhiteSpace(request.Text))
        {
            return BadRequest("Potrebno je da budu postavljeni i tekst i korisničko ime");
        }   

        var username = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value
            ?? throw new UnauthorizedAccessException("Token ne sadrži korisničko ime");

        var message = new Srbopoly.Persistance.Services.Messaging.ChatMessage
        {
            Username = username,
            Text = request.Text,
            GameId = gameId,
            SentAt = DateTime.UtcNow
        };

        await _chatPublisher.PublishAsync(gameId, message);

        return NoContent();
    }
}