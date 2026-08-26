namespace Backend.Repository;

using Microsoft.EntityFrameworkCore;
using Backend.Persistence.Entities;

public class GameRepository : IGameRepository
{
    private readonly SrbopolyContext _context;

    public GameRepository(SrbopolyContext context)
    {
        _context = context;
    }

    public async Task<GameEntity?> GetByIdAsync(Guid gameId)
    {
        return await _context.Games
            .Include(g => g.Players)
            .Include(g => g.PropertyFieldStates)
            .FirstOrDefaultAsync(g => g.GameId == gameId);
    }

    public async Task UpsertAsync(GameEntity entity)
    {
        var existing = await _context.Games
            .Include(g => g.Players)
            .Include(g => g.PropertyFieldStates)
            .FirstOrDefaultAsync(g => g.GameId == entity.GameId);

        if (existing is null)
        {
            await _context.Games.AddAsync(entity);
        }
        else if (entity.Version >= existing.Version)
        {
            ApplyUpdate(existing, entity);
        }

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid gameId)
    {
        var entity = await _context.Games.FindAsync(gameId);
        if (entity is not null)
        {
            _context.Games.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    private static void ApplyUpdate(GameEntity existing, GameEntity incoming)
    {
        existing.Version = incoming.Version;
        existing.MaxTurns = incoming.MaxTurns;
        existing.CurrentRound = incoming.CurrentRound;
        existing.CurrentPlayerIndex = incoming.CurrentPlayerIndex;
        existing.CurrentTurnPlayerId = incoming.CurrentTurnPlayerId;
        existing.CurrentTurnPhase = incoming.CurrentTurnPhase;
        existing.PendingPurchaseFieldId = incoming.PendingPurchaseFieldId;
        existing.ChanceDeckCardIds = incoming.ChanceDeckCardIds;
        existing.SurpriseDeckCardIds = incoming.SurpriseDeckCardIds;
        existing.SavedAtUtc = incoming.SavedAtUtc;

        existing.Players.Clear();
        foreach (var p in incoming.Players)
            existing.Players.Add(p);

        existing.PropertyFieldStates.Clear();
        foreach (var f in incoming.PropertyFieldStates)
            existing.PropertyFieldStates.Add(f);
    }

}