namespace GameService.Services.Messaging.PersistanceMessaging;

public class GameStateEntity
{
    public Guid GameId { get; set; }
    public string StateJson { get; set; } = string.Empty;
    public DateTime SavedAtUtc { get; set; }
}