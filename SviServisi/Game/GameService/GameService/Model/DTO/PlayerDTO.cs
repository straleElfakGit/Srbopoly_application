namespace GameService.Model.Dto;

using GameService.Model.Enums;
using Srbopoly.Contracts.Enums;

public record PlayerDto(
    int Id, string Name, int Position, int Money,
    bool IsInJail, int JailTurnsSpent, bool IsBankrupt, int ConsecutiveDoubles,
    Color Color,
    IReadOnlyList<CardDeckType> HeldGetOutOfJailCardDecks);