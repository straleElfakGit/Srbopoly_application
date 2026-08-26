namespace LobbyService.Messaging;

using Srbopoly.Contracts;

public interface IGameLifecyclePublisher
{
    Task PublishGameStartedAsync(GameStartedMessage message);
}