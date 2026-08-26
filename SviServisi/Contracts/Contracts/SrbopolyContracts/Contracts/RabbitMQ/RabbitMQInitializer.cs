namespace Srbopoly.Services.Messaging;

public class RabbitMqInitializer : IHostedService
{
    private readonly RabbitMqConnection _connection;

    public RabbitMqInitializer(IRabbitMqConnection connection)
    {
        _connection = (RabbitMqConnection)connection;
    }

    public Task StartAsync(CancellationToken cancellationToken) =>
        _connection.InitializeAsync();

    public Task StopAsync(CancellationToken cancellationToken) =>
        Task.CompletedTask;
}