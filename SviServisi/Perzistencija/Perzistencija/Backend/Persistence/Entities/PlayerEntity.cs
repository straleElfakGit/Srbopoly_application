using System.ComponentModel.DataAnnotations.Schema;
using Srbopoly.Contracts.Enums;
using System.Text.Json.Serialization;

namespace Backend.Persistence.Entities
{
    [PrimaryKey(nameof(GameId), nameof(PlayerId))]
    public class PlayerEntity
    {
        [ForeignKey(nameof(Game))]
        public Guid GameId { get; set; }

        public int PlayerId { get; set; } 

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int Position { get; set; }

        [Required]
        public int Money { get; set; }

        [Required]
        public bool IsInJail { get; set; }

        [Required]
        public int JailTurnsSpent { get; set; }

        [Required]
        public bool IsBankrupt { get; set; }

        [Required]
        public int ConsecutiveDoubles { get; set; }

        [Required]
        public Color Color { get; set; }

        [Required]
        public int? ChanceGetOutOfJailCardId { get; set; }

        [Required]
        public int? SurpriseGetOutOfJailCardId { get; set; }

        [JsonIgnore]
        public GameEntity Game { get; set; } = null!;
    }
}
