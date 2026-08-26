using System.Runtime.InteropServices;

namespace GameService.Model.CardCatalog;

public class CardDeck
{
    private readonly Queue<int> _cards;

    public int Count => _cards.Count;

    public CardDeck(IEnumerable<int> cardIds)
    {
        var list = cardIds.ToList();
        Random.Shared.Shuffle(CollectionsMarshal.AsSpan(list));
        _cards = new Queue<int>(list);
    }

    private CardDeck(Queue<int> exactOrder)
    {
        _cards = exactOrder;
    }

    public static CardDeck Restore(IEnumerable<int> exactOrder) => new(new Queue<int>(exactOrder));

    public IReadOnlyList<int> Cards => _cards.ToArray();

    public int Draw() => _cards.Dequeue();

    public void Return(int cardId) => _cards.Enqueue(cardId);
}