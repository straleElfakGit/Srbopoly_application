namespace GameService.Services.GameLogicService.Commands.Helpers;

using GameService.Model.Fields;

public static class TradeValidationHelper
{
    public static bool TryGetOwnedProperties(IReadOnlyList<int> fieldIds, int ownerId, TurnContext context, out string? error)
    {
        foreach (var fieldId in fieldIds)
        {
            if (context.Board.Fields.ElementAtOrDefault(fieldId) is not PropertyField property)
            {
                error = $"Invalid field id {fieldId}";
                return false;
            }
            if (property.OwnerId != ownerId)
            {
                error = $"Player does not own field {fieldId}";
                return false;
            }
            if (property.IsMortgaged)
            {
                error = $"Cannot trade mortgaged property (field {fieldId})";
                return false;
            }
        }
        error = null;
        return true;
    }
}