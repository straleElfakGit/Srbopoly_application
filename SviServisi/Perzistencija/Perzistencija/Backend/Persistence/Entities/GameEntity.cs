using System.ComponentModel.DataAnnotations.Schema;
using Srbopoly.Contracts.Enums;

namespace Backend.Persistence.Entities
{
    public class GameEntity
{
    [Key]
    public Guid GameId { get; set; }

    [Required]
    public long Version { get; set; }

    [Required]
    public int MaxTurns { get; set; }

    [Required]
    public int CurrentRound { get; set; }

    [Required]
    public int CurrentPlayerIndex { get; set; }

    [Required]
    public int CurrentTurnPlayerId { get; set; }

    [Required]
    public TurnPhase CurrentTurnPhase { get; set; }

    public int? PendingPurchaseFieldId { get; set; }

    [Required]
    public int[] ChanceDeckCardIds { get; set; } = Array.Empty<int>();

    [Required]
    public int[] SurpriseDeckCardIds { get; set; } = Array.Empty<int>();

    [Required]
    public DateTime SavedAtUtc { get; set; }

    [ForeignKey(nameof(Board))]
    public int? BoardId { get; set; }
    public BoardEntity? Board { get; set; }

    public List<PlayerEntity> Players { get; set; } = new();
    public List<PropertyFieldStateEntity> PropertyFieldStates { get; set; } = new();
}
}
