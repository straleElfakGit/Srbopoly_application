namespace GameService.Services.Helpers;

using GameService.Model;
using GameService.Services.GameSessionService;
using GameService.Model.Enums;
using GameService.Services.Messaging.PersistanceMessaging;

public static class GameLifecycleHelper
{
    public static async Task HandleIfGameOverAsync(
        Guid gameId,
        GameState state,
        IGameSessionManager sessionManager,
        IGameStatePersistenceService persistenceService)
    {
        if (state.CurrentTurn.Phase != TurnPhase.GameOver)
            return;

        await persistenceService.DeleteAsync(gameId);
        sessionManager.RemoveSession(gameId);
    }
}