using LobbyService.Model;
using Srbopoly.Contracts.Enums;

namespace LobbyService;

public interface ILobbyActionService
{
    Task<Lobby> ChangeColorAsync(string accessCode, int userId, Color newColor);
    Task<Lobby> ToggleReadyAsync(string accessCode, int userId);
    Task<Lobby> RollDiceAsync(string accessCode, int userId, int rolledNumber);
    Task<Lobby> SetMaxPlayCount(string accessCode, int userId, int maxPlayCout);
    Task<Guid> StartGameAsync(string accessCode, int userId);
}