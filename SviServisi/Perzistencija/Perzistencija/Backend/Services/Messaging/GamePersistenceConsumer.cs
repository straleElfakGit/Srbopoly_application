namespace Backend.Services.Messaging;

using System.Text;
using System.Text.Json;
using RabbitMQ.Client.Events;
using RabbitMQ.Client;
using Srbopoly.Contracts;
using Srbopoly.Services.Messaging;
using Backend.Repository;
using Backend.Persistence.Mappers;

public class GamePersistenceConsumer : BackgroundService
{
    private readonly IRabbitMqConnection _rabbitMqConnection;
    private readonly IServiceScopeFactory _scopeFactory;
    private IChannel _channel = null!;

    public GamePersistenceConsumer(IRabbitMqConnection rabbitMqConnection, IServiceScopeFactory scopeFactory)
    {
        _rabbitMqConnection = rabbitMqConnection;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _channel = _rabbitMqConnection.GetChannel();
        const string queueName = "persistence_service_game_state_queue";

        await _channel.QueueDeclareAsync(queue: queueName, durable: true, exclusive: false, autoDelete: false);
        await _channel.QueueBindAsync(queue: queueName, exchange: "game_persistence_exchange", routingKey: "game.save");
        await _channel.QueueBindAsync(queue: queueName, exchange: "game_persistence_exchange", routingKey: "game.delete");

        var consumer = new AsyncEventingBasicConsumer(_channel);

        consumer.ReceivedAsync += async (sender, args) =>
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<IGameRepository>();
                var json = Encoding.UTF8.GetString(args.Body.ToArray());

                switch (args.RoutingKey)
                {
                    case "game.save":
                        var saveMsg = JsonSerializer.Deserialize<GameStateSaveRequestedMessage>(json, ContractsJsonOptions.Default)!;
                        var wireDto = JsonSerializer.Deserialize<GameStateWireDto>(saveMsg.StateJson, ContractsJsonOptions.Default)!;
                        var entity = GameStateMapper.ToEntity(wireDto, saveMsg.SavedAtUtc);
                        await repository.UpsertAsync(entity);
                        break;

                    case "game.delete":
                        var deleteMsg = JsonSerializer.Deserialize<GameStateDeleteRequestedMessage>(json, ContractsJsonOptions.Default)!;
                        await repository.DeleteAsync(deleteMsg.GameId);
                        break;
                }

                await _channel.BasicAckAsync(args.DeliveryTag, false);
            }
            catch (Exception)
            {
                await _channel.BasicNackAsync(args.DeliveryTag, false, requeue: true);
            }
        };

        await _channel.BasicConsumeAsync(queue: queueName, autoAck: false, consumer: consumer);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}