namespace GameService.Model.CardCatalog;

using GameService.Services.GameLogicService.CardEffects;

public record CardDefinition(int Id, string Text, ICardEffect Effect, bool Keepable = false);