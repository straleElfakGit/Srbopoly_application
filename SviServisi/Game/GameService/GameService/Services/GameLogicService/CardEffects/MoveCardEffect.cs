namespace GameService.Services.GameLogicService.CardEffects;

using GameService.Model;
using GameService.Model.Fields;

public class AdvanceToFieldEffect : ICardEffect
{
    private readonly int _fieldId;
    public AdvanceToFieldEffect(int fieldId) => _fieldId = fieldId;

    public void Apply(TurnContext context, Player player)
    {
        var target = context.Board.IndexOfId( _fieldId);
        context.MovePlayer(player, target);   
    }
}

public class AdvanceToNearestFieldEffect<TField> : ICardEffect where TField : Field
{
    public void Apply(TurnContext context, Player player)
    {
        var target = context.Board.FindNearestPosition<TField>(player.Position);
        context.MovePlayer(player, target);
    }
}

public class GoBackSpacesEffect : ICardEffect
{
    private readonly int _spaces;
    public GoBackSpacesEffect(int spaces) => _spaces = spaces;

    public void Apply(TurnContext context, Player player)
    {
        var count = context.Board.Count;
        var newPosition = ((player.Position - _spaces) % count + count) % count;
        context.MovePlayer(player, newPosition, checkPassedGo: false);
    }
}

public class GoToJailEffect : ICardEffect
{
    public void Apply(TurnContext context, Player player) => context.SendToJail(player);
}