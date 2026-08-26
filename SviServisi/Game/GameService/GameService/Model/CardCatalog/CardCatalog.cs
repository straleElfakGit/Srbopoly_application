using System.ComponentModel;
using GameService.Model.Enums;
using GameService.Services.GameBuilderService;

namespace GameService.Model.CardCatalog;

public class CardCatalog : ICardCatalog
{
    private readonly Dictionary<int, CardDefinition> _chanceCards;
    private readonly Dictionary<int, CardDefinition> _surpriseCards;

    public CardCatalog()
    {
        _chanceCards = ChanceCardData.Build();
        _surpriseCards = SurpriseCardsData.Build();
    }

    public CardDefinition GetChanceCard(int id) => _chanceCards[id];
    public CardDefinition GetSurpriseCard(int id) => _surpriseCards[id];
    public CardDefinition GetCard(CardDeckType deckType, int id)
    {
        if(deckType == CardDeckType.ChanseCardDeck)
            return GetChanceCard(id);
        if(deckType == CardDeckType.SurpriseCardDeck)
            return GetSurpriseCard(id);
        throw new InvalidEnumArgumentException($"Nema spila sa tipom karata: {deckType.ToString()}");   
    }

    public IEnumerable<int> GetCardIds(CardDeckType deckType)
    {
        if (deckType == CardDeckType.ChanseCardDeck)
            return _chanceCards.Keys;
        if (deckType == CardDeckType.SurpriseCardDeck)
            return _surpriseCards.Keys;
        throw new InvalidEnumArgumentException($"Nema špila sa tipom karata: {deckType}");
    }
}