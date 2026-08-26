namespace GameService.Services.GameLogicService.PaymentLogic;

public interface IPayer
{
    int Id { get; }
    void PayMoney(int amount);
    void ReceiveMoney(int amount);
}