namespace GameService.Services.Messaging;

using System.Text;
using System.Text.Json;
using RabbitMQ.Client.Events;
using RabbitMQ.Client;
using Srbopoly.Contracts;
using Srbopoly.Services.Messaging;
using GameService.Services.GameBuilderService;
using GameService.Services.GameSessionService;

public class GameStartedConsumer : BackgroundService
{
    private readonly IRabbitMqConnection _rabbitMqConnection;
    private readonly IServiceScopeFactory _scopeFactory;
    private IChannel _channel = null!;

    public GameStartedConsumer(IRabbitMqConnection rabbitMqConnection, IServiceScopeFactory scopeFactory)
    {
        _rabbitMqConnection = rabbitMqConnection;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _channel = _rabbitMqConnection.GetChannel();
        const string queueName = "game_service_game_started_queue";

        await _channel.QueueDeclareAsync(queue: queueName, durable: true, exclusive: false, autoDelete: false);
        await _channel.QueueBindAsync(queue: queueName, exchange: "game_lifecycle_exchange", routingKey: "game.started");

        var consumer = new AsyncEventingBasicConsumer(_channel);

        consumer.ReceivedAsync += async (sender, args) =>
        {
            try
            {
                var json = Encoding.UTF8.GetString(args.Body.ToArray());
                var message = JsonSerializer.Deserialize<GameStartedMessage>(json);

                if (message is not null)
                {
                    using var scope = _scopeFactory.CreateScope();
                    var gameBuilder = scope.ServiceProvider.GetRequiredService<IGameBuilder>();
                    var gameCreator = scope.ServiceProvider.GetRequiredService<GameCreator>();
                    var sessionManager = scope.ServiceProvider.GetRequiredService<IGameSessionManager>();

                    var state = gameCreator.CreateStandardGame(message.Players, gameBuilder, message.MaxTurns);
                    sessionManager.CreateSession(message.GameId, state);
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