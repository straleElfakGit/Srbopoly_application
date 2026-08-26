namespace GameService.Model;

using Srbopoly.Contracts.Enums;
using GameService.Model.Enums;
using GameService.Services.GameLogicService.PaymentLogic;

public class Player : IPayer
{
    public int Id { get; init; }
    public string Name { get; init; }
    public int Position { get; set; }
    public int Money { get; private set; } = 1500;
    public bool IsInJail { get; set; }
    public int JailTurnsSpent { get; set; } = 0;
    public bool IsBankrupt { get; private set; }
    public int ConsecutiveDoubles { get; set; } = 0;

    public  Color Color { get; init; }

    public Player(int id, string name, int startingMoney, Color color)
    {
        Id = id;
        Name = name;
        Money = startingMoney;
        Color = color;
    }

    public List<(CardDeckType DeckType, int CardId)> HeldGetOutOfJailCards { get; } = new();

    public void MoveTo(int position) => Position = position;

    /*public void PayMoney(int amount)
    {
        if (amount > Money)
        {
            Money = 0;
            MarkBankrupt();
            return;
        }
        Money -= amount;
    }
    
    public void ReceiveMoney(int amount) => Money += amount;
    */

    void IPayer.PayMoney(int amount)
    {
        if (amount > Money)
        {
            Money = 0;
            MarkBankrupt();
            return;
        }
        Money -= amount;
    }

    void IPayer.ReceiveMoney(int amount) => Money += amount;
    public void MarkBankrupt() => IsBankrupt = true;
}