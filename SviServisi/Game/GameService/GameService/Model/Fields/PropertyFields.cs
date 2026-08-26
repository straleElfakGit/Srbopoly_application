namespace GameService.Model.Fields;

using GameService.Model.Enums;
using GameService.Services.GameLogicService.FieldEffects;

public abstract class PropertyField : Field
{
    public int Price { get; init; }
    public int MortgageValue { get; init; }
    public int? OwnerId { get; set; }
    public bool IsMortgaged { get; set; }

    public bool IsOwned => OwnerId is not null;
    public int UnmortgageCost => (int)Math.Ceiling(MortgageValue * 1.1);
    public abstract int CalculateRent(GameState state);

    public override ILandingStrategy LandingStrategy => new PropertyLandingStrategy();
}

public class CityField : PropertyField
{
    public required CityGroup Group { get; init; }
    public int HouseCount { get; set; } // 0-4, 5 = hotel
    public required int[] RentTable { get; init; } // [baseRent, 1house, 2houses, 3houses, 4houses, hotel]
    public int HousePrice { get; init; }

    public override int CalculateRent(GameState state)
    {
        if (IsMortgaged) 
            return 0;
        var ownsWholeGroup = state.Board.OwnsAllInGroup(OwnerId!.Value, Group);
        if (HouseCount == 0 && ownsWholeGroup) 
            return RentTable[0] * 2;
        return RentTable[HouseCount];
    }
}

public class NationalParkField : PropertyField
{
    public override int CalculateRent(GameState state)
    {
        if (IsMortgaged) 
            return 0;
        var ownedCount = state.Board.CountOwnedInCategory(OwnerId!.Value, FieldCategory.NationalPark);
        return ownedCount 
        switch 
        { 
            1 => 25, 
            2 => 50, 
            3 => 100, 
            4 => 200,
            5 => 500, 
            _ => 0 
        };
    }
}

public class UtilityField : PropertyField
{
    public override int CalculateRent(GameState state)
    {
        if (IsMortgaged) 
            return 0;
        var ownedCount = state.Board.CountOwnedInCategory(OwnerId!.Value, FieldCategory.Utility);
        var multiplier = ownedCount == 1 ? 4 : 10;
        return state.LastDiceRoll!.Total * multiplier;
    }
}