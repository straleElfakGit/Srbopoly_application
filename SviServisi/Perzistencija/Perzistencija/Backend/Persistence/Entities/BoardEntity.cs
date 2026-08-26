namespace Backend.Persistence.Entities;

public class BoardEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int[] FieldOrder { get; set; } = Array.Empty<int>(); 

    public List<GameEntity> Games { get; set; } = new();
}
