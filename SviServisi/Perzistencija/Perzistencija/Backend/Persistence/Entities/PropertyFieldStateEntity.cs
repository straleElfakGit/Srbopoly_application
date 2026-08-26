using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Backend.Persistence.Entities
{
    [PrimaryKey(nameof(GameId), nameof(FieldId))]
    public class PropertyFieldStateEntity
    {
        [ForeignKey(nameof(Game))]
        public Guid GameId { get; set; }

        public int FieldId { get; set; }

        public int? OwnerId { get; set; }

        [Required]
        public bool IsMortgaged { get; set; }

        [Required]
        public int HouseCount { get; set; }

        [JsonIgnore]
        public GameEntity Game { get; set; } = null!;
    }
}
