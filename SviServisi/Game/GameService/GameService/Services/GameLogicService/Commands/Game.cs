namespace GameService.Services.GameLogicService.Commands;

using GameService.Model;
using GameService.Model.Enums;
using GameService.Model.CardCatalog;

public partial class Game
{
    private readonly GameState _state;
    private readonly ICardCatalog _cardCatalog;

    public Game(GameState state, ICardCatalog cardCatalog)
    {
        _state = state;
        _cardCatalog = cardCatalog;
    }

    public CommandResult Handle(ICommand command)
    {
        if (_state.CurrentTurn.Phase == TurnPhase.GameOver)
            return CommandResult.Fail("Game has already ended");
        
        var context = new TurnContext(_state, _cardCatalog);

        var IsExecutable = command.IsExecutable(context);
        if(!IsExecutable.Success)
            return CommandResult.Fail(IsExecutable.Error!);

        var outcome = command.Execute(context);
        if (!outcome.Success)
            return CommandResult.Fail(outcome.Error!);

        if (_state.CurrentTurn.Phase == TurnPhase.TurnEnded)
            AdvanceToNextPlayer(context);

        _state.Version++;

        return CommandResult.Ok(context.ClearEvents());
    }

    private void AdvanceToNextPlayer(TurnContext context)
    {
        context.RaiseEvent(new TurnEndedEvent(_state.CurrentTurn.PlayerId));

        var nextIndex = GetNextActivePlayerIndex(_state.CurrentPlayerIndex);
        if (nextIndex is null)
        {
            var winner = _state.Players.First(p => !p.IsBankrupt);
            EndGame(winner.Id, context, GameEndReason.LastPlayerStanding);
            return;
        }

        if (nextIndex.Value <= _state.CurrentPlayerIndex)
        {
            _state.CurrentRound++;

            if (_state.CurrentRound >= _state.MaxTurns)
            {
                var winnerId = DetermineWinnerByWealth();
                EndGame(winnerId, context, GameEndReason.TurnLimitReached);
                return;
            }
        }

        _state.CurrentPlayerIndex = nextIndex.Value;
        _state.CurrentTurn = new ActiveTurnState { PlayerId = _state.Players[_state.CurrentPlayerIndex].Id };

        context.RaiseEvent(new PlayerTurnStartedEvent(_state.CurrentTurn.PlayerId));
    }

    private int? GetNextActivePlayerIndex(int fromIndex)
    {
        var count = _state.Players.Count;
        for (int offset = 1; offset < count; offset++)
        {
            var idx = (fromIndex + offset) % count;
            if (!_state.Players[idx].IsBankrupt)
                return idx;
        }
        return null;
    }
}