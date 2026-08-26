namespace LobbyService.Messaging;

using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using Srbopoly.Contracts;
using Srbopoly.Services.Messaging;

public class RabbitMqGameLifecyclePublisher : IGameLifecyclePublisher
{
    private readonly IRabbitMqConnection _rabbitMqConnection;

    public RabbitMqGameLifecyclePublisher(IRabbitMqConnection rabbitMqConnection)
    {
        _rabbitMqConnection = rabbitMqConnection;
    }

    public async Task PublishGameStartedAsync(GameStartedMessage message)
    {
        var channel = await _rabbitMqConnection.GetConnection().CreateChannelAsync();

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
        var properties = new BasicProperties { Persistent = true };

        await channel.BasicPublishAsync(
            exchange: "game_lifecycle_exchange",
            routingKey: "game.started",
            mandatory: false,
            basicProperties: properties,
            body: body);

        await channel.CloseAsync();
    }
}