namespace GameService.Model.CardCatalog;

using GameService.Model.Enums;

public interface ICardCatalog
{
    CardDefinition GetChanceCard(int id);
    CardDefinition GetSurpriseCard(int id);
    CardDefinition GetCard(CardDeckType deckType, int id);
    IEnumerable<int> GetCardIds(CardDeckType deckType);
}