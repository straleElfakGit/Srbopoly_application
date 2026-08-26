namespace GameService.Services.GameLogicService.PaymentLogic;

public class Bank : IPayer
{
    public static readonly Bank Instance = new();

    private Bank() { }

    
    public int Id => -1;
    public void PayMoney(int amount)
    {
        // Banka ne placa nista, banka ima beskonacno para.
    }
    public void ReceiveMoney(int amount)
    {
        // Banka moze da primi koliko god para.
    }
}