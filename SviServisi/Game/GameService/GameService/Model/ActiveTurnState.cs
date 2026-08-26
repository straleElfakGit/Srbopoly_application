namespace GameService.Model;

using GameService.Model.Enums;

public record PendingTrade(
    Guid Id,
    int ProposerId,
    int RecipientId,
    IReadOnlyList<int> OfferedPropertyIds,
    int OfferedMoney,
    IReadOnlyList<int> RequestedPropertyIds,
    int RequestedMoney);

public class ActiveTurnState
{
    public required int PlayerId { get; init; }
    public TurnPhase Phase { get; set; } = TurnPhase.AwaitingRoll;
    public int? PendingPurchaseFieldId { get; set; }
    public PendingTrade? PendingTrade { get; set; }
}