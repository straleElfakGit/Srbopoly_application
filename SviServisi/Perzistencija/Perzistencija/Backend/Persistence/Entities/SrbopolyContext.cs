
namespace Backend.Persistence.Entities;

public class SrbopolyContext : DbContext
{

    public DbSet<BoardEntity> Boards {get; set;}
    public DbSet<GameEntity> Games {get; set;}
    public DbSet<PropertyFieldStateEntity> PropertyFields {get; set;}
    public DbSet<PlayerEntity> Players {get; set;}

    public SrbopolyContext(DbContextOptions options) : base(options) {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GameEntity>()
            .Property(g => g.CurrentTurnPhase)
            .HasConversion<string>();

        modelBuilder.Entity<PlayerEntity>()
            .Property(p => p.Color)
            .HasConversion<string>();
    }
}