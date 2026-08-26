
using GameService.Model.Enums;
using GameService.Model;
using Srbopoly.Contracts;

namespace GameService.Services.GameBuilderService;

public interface IGameBuilder
{
    IGameBuilder Reset();
    IGameBuilder SetBoard(BoardType boardType);
    IGameBuilder CreateDecks();
    IGameBuilder SetPlayers(IReadOnlyList<GameParticipant> participants);
    IGameBuilder SetMaxNumberOfTurns(int maxTurns);
    IGameBuilder SetStartingMoney(int amount);

    GameState Build();
}