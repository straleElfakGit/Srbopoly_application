using Microsoft.AspNetCore.SignalR;
using LobbyService.Hubs.ConnectionMapping;
using Srbopoly.Contracts.Enums;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace LobbyService.Hubs;

[Authorize]
public class LobbyHub : Hub
{
    private readonly ILobbyService _lobbyService;
    private readonly ILobbyActionService _actionService;
    private readonly ConnectionMappingService _mapping;

    public LobbyHub(ILobbyService lobbyService, 
        ILobbyActionService actionService, 
        ConnectionMappingService mapping)
    {
        _lobbyService = lobbyService;
        _actionService = actionService;
        _mapping = mapping;
    }

    private int ExternalUserId =>
        int.Parse(Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? throw new HubException("Token does not contain a user identifier"));

    public async Task JoinLobbyGroup(string accessCode, int userId)
    {
        userId = ExternalUserId;

        await Groups.AddToGroupAsync(Context.ConnectionId, accessCode);
        _mapping.Add(Context.ConnectionId, accessCode, userId);

        var lobby = await _lobbyService.GetLobbyAsync(accessCode);
        
        if (lobby != null)
        {
            await Clients.Group(accessCode).SendAsync("LobbyStateUpdated", lobby);
        }
    }

    public async Task LeaveLobbyGroup(string accessCode)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, accessCode);

        var lobby = await _lobbyService.GetLobbyAsync(accessCode);
        
        if (lobby != null)
        {
            await Clients.Group(accessCode).SendAsync("LobbyStateUpdated", lobby);
        }
    }

    public async Task ChangeColor(string accessCode, int userId, int colorCode)
    {
        userId = ExternalUserId;

        try
        {
            var updatedLobby = await _actionService.ChangeColorAsync(accessCode, userId, (Color)colorCode);
            await Clients.Group(accessCode).SendAsync("LobbyStateUpdated", updatedLobby);
        }
        catch (Exception ex)
        {
            await Clients.Caller.SendAsync("Error", ex.Message);
        }
    }

    public async Task SetMaxPlayCount(string accessCode, int userId, int maxPlayCout)
    {
        userId = ExternalUserId;

        try
        {
            var updatedLobby = await _actionService.SetMaxPlayCount(accessCode, userId, maxPlayCout);
            await Clients.Group(accessCode).SendAsync("LobbyStateUpdated", updatedLobby);
        }
        catch (Exception ex)
        {
            await Clients.Caller.SendAsync("Error", ex.Message);
        }
    }

    public async Task ToggleReady(string accessCode, int userId)
    {
        userId = ExternalUserId;
        var updatedLobby = await _actionService.ToggleReadyAsync(accessCode, userId);
        await Clients.Group(accessCode).SendAsync("LobbyStateUpdated", updatedLobby);
    }

    public async Task RollDice(string accessCode, int userId, int rolledNumber)
    {
        userId = ExternalUserId;
        var updatedLobby = await _actionService.RollDiceAsync(accessCode, userId, rolledNumber);
        await Clients.Group(accessCode).SendAsync("LobbyStateUpdated", updatedLobby);
    }

    public async Task StartGame(string accessCode, int userId)
    {
        userId = ExternalUserId;
        try
        {
            var gameId =  await _actionService.StartGameAsync(accessCode, userId);
            await Clients.Group(accessCode).SendAsync("GameStarted", gameId);
        }
        catch (Exception ex)
        {
            await Clients.Caller.SendAsync("Error", ex.Message);
        }
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (_mapping.TryGet(Context.ConnectionId, out var accessCode, out var userId))
        {
            await _lobbyService.RemovePlayerAsync(accessCode, userId);
            var lobby = await _lobbyService.GetLobbyAsync(accessCode);
            if (lobby != null)
            {
                await Clients.Group(accessCode).SendAsync("LobbyStateUpdated", lobby);
            }
            _mapping.Remove(Context.ConnectionId);
        }
        await base.OnDisconnectedAsync(exception);
    }
}