namespace GameService.Services.Messaging.PersistanceMessaging;

using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using GameService.Model;
using Srbopoly.Services.Messaging;
using Srbopoly.Contracts;
using GameService.Services.Mappers;

public class GameStatePersistenceService : IGameStatePersistenceService
{
    private readonly IRabbitMqConnection _rabbitMqConnection;
    private readonly HttpClient _persistenceHttpClient;

    public GameStatePersistenceService(IRabbitMqConnection rabbitMqConnection, HttpClient persistenceHttpClient)
    {
        _rabbitMqConnection = rabbitMqConnection;
        _persistenceHttpClient = persistenceHttpClient;
    }

    public async Task SaveAsync(Guid gameId, GameState state)
    {
        var channel = await _rabbitMqConnection.GetConnection().CreateChannelAsync();

        var wireDto = GameStateWireMapper.ToWireDto(gameId, state);
        var stateJson = JsonSerializer.Serialize(wireDto, ContractsJsonOptions.Default);

        var message = new GameStateSaveRequestedMessage(gameId, stateJson, state.Version, DateTime.UtcNow);

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message, ContractsJsonOptions.Default));
        var properties = new BasicProperties { Persistent = true };

        await channel.BasicPublishAsync(
            exchange: "game_persistence_exchange",
            routingKey: "game.save",
            mandatory: false,
            basicProperties: properties,
            body: body);

        await channel.CloseAsync();
    }

    public async Task DeleteAsync(Guid gameId)
    {
        var channel = await _rabbitMqConnection.GetConnection().CreateChannelAsync();

        var message = new GameStateDeleteRequestedMessage(gameId);
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
        var properties = new BasicProperties { Persistent = true };

        await channel.BasicPublishAsync(
            exchange: "game_persistence_exchange",
            routingKey: "game.delete",
            mandatory: false,
            basicProperties: properties,
            body: body);

        await channel.CloseAsync();
    }

    public async Task<GameState?> LoadAsync(Guid gameId)
    {
        var response = await _persistenceHttpClient.GetAsync($"api/games/{gameId}/state");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        var wireDto = JsonSerializer.Deserialize<GameStateWireDto>(json, ContractsJsonOptions.Default)!;
        
        return GameStateWireMapper.FromWireDto(wireDto);
    }
}