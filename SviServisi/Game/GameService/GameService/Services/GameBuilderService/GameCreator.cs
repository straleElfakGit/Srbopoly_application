using GameService.Model;
using GameService.Model.Enums;
using Srbopoly.Contracts;

namespace GameService.Services.GameBuilderService;

public class GameCreator
{
    public GameState CreateStandardGame(IReadOnlyList<GameParticipant> participants, IGameBuilder builder, int maxTurns = 50)
    {
        return builder
            .Reset()
            .SetBoard(BoardType.Standard)
            .CreateDecks()
            .SetPlayers(participants)
            .SetMaxNumberOfTurns(maxTurns)
            .Build(); 
    }
}