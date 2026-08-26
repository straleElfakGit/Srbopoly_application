namespace GameService.Model.Fields;

using GameService.Services.GameLogicService.FieldEffects;

public abstract partial class Field
{
    public int Id { get; init; }
    public required string Name { get; init; }

    public abstract ILandingStrategy LandingStrategy { get; }
}