namespace GameService.Model;

public record DiceRoll(int Die1, int Die2)
{
    public bool IsDouble => Die1 == Die2;
    public int Total => Die1 + Die2;

    public static DiceRoll Random()
    {
        return new DiceRoll(
            System.Random.Shared.Next(1, 7), 
            System.Random.Shared.Next(1, 7)
        );
    }
}