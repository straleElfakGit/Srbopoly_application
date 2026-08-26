namespace GameService.Model.Fields;

using GameService.Model.Enums;
using GameService.Services.GameLogicService.FieldEffects;

public class GoField : Field
{
    public override ILandingStrategy LandingStrategy => new GoLandingStrategy();
}

public class TaxField : Field
{
    public required int Amount { get; init; }
    public override ILandingStrategy LandingStrategy => new TaxLandingStrategy();
}

public class CardField : Field
{
    public required CardDeckType DeckType { get; init; }
    public override ILandingStrategy LandingStrategy => new DrawCardLandingStrategy();
}

public class JailField : Field
{
    public override ILandingStrategy LandingStrategy => new NoOpLandingStrategy();
}

public class GoToJailField : Field
{
    public override ILandingStrategy LandingStrategy => new GoToJailLandingStrategy();
}

public class FreeParkingField : Field
{
    public override ILandingStrategy LandingStrategy => new NoOpLandingStrategy();
}