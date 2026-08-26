namespace Srbopoly.Persistance.Services.Messaging;

public class ChatMessage
    {
        public string? Username {get; set;}
        public string? Text {get; set;}
        public int GameId {get; set;}
        public DateTime SentAt {get; set;}
    }