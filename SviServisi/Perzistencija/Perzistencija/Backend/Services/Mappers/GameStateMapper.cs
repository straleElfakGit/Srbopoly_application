namespace Backend.Persistence.Mappers;

using Backend.Persistence.Entities;
using Srbopoly.Contracts.Enums;
using Srbopoly.Contracts;

public static class GameStateMapper
{
    public static GameEntity ToEntity(GameStateWireDto dto, DateTime savedAtUtc) => new()
    {
        GameId = dto.GameId,
        Version = dto.Version,
        MaxTurns = dto.MaxTurns,
        CurrentRound = dto.CurrentRound,
        CurrentPlayerIndex = dto.CurrentPlayerIndex,
        CurrentTurnPlayerId = dto.CurrentTurnPlayerId,
        CurrentTurnPhase = Enum.Parse<TurnPhase>(dto.CurrentTurnPhase),
        PendingPurchaseFieldId = dto.PendingPurchaseFieldId,
        ChanceDeckCardIds = dto.ChanceDeckCardIds.ToArray(),
        SurpriseDeckCardIds = dto.SurpriseDeckCardIds.ToArray(),
        SavedAtUtc = savedAtUtc,
        Players = dto.Players.Select(p => ToPlayerEntity(dto.GameId, p)).ToList(),
        PropertyFieldStates = dto.FieldStates.Select(f => ToFieldStateEntity(dto.GameId, f)).ToList()
    };

    private static PlayerEntity ToPlayerEntity(Guid gameId, PlayerWireDto p) => new()
    {
        GameId = gameId,
        PlayerId = p.PlayerId,
        Name = p.Name,
        Position = p.Position,
        Money = p.Money,
        IsInJail = p.IsInJail,
        JailTurnsSpent = p.JailTurnsSpent,
        IsBankrupt = p.IsBankrupt,
        ConsecutiveDoubles = p.ConsecutiveDoubles,
        Color = p.Color,
        ChanceGetOutOfJailCardId = p.HasChanceGetOutOfJailCard,
        SurpriseGetOutOfJailCardId = p.HasSurpriseGetOutOfJailCard
    };

    private static PropertyFieldStateEntity ToFieldStateEntity(Guid gameId, FieldStateWireDto f) => new()
    {
        GameId = gameId,
        FieldId = f.FieldId,
        OwnerId = f.OwnerId,
        IsMortgaged = f.IsMortgaged,
        HouseCount = f.HouseCount
    };

    public static GameStateWireDto ToDto(GameEntity entity) => new(
        entity.GameId,
        entity.Version,
        entity.MaxTurns,
        entity.CurrentRound,
        entity.CurrentPlayerIndex,
        entity.CurrentTurnPlayerId,
        entity.CurrentTurnPhase.ToString(),
        entity.PendingPurchaseFieldId,
        entity.ChanceDeckCardIds,
        entity.SurpriseDeckCardIds,
        entity.Players.Select(ToPlayerDto).ToList(),
        entity.PropertyFieldStates.Select(ToFieldStateDto).ToList());

    private static PlayerWireDto ToPlayerDto(PlayerEntity p) => new(
        p.PlayerId, p.Name, p.Position, p.Money,
        p.IsInJail, p.JailTurnsSpent, p.IsBankrupt, p.ConsecutiveDoubles,
        p.Color,
        p.ChanceGetOutOfJailCardId, p.SurpriseGetOutOfJailCardId);

    private static FieldStateWireDto ToFieldStateDto(PropertyFieldStateEntity f) => new(
        f.FieldId, f.OwnerId, f.IsMortgaged, f.HouseCount);
}