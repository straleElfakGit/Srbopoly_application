using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Srbopoly.Services.Messaging.ChatHub;

[Authorize]
public class ChatHub : Hub
{

    private string Username =>
        Context.User?.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value
        ?? throw new HubException("Token does not contain a username");
        
    public async Task JoinGameGroup(int gameId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"game-{gameId}");
    }

    public async Task LeaveGameGroup(int gameId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"game-{gameId}");
    }
}