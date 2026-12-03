using ChaosJack.Core.Scene;
using LibCore.State;
using R3;
using System.Collections.Generic;
using System.Threading;

namespace ChaosJack.Core.Blackjack.State
{
    public sealed class BlackjackStateMachine : SingleStateMachine<BlackjackStateType, BlackjackStateBase>
    {
        public BlackjackStateMachine(BlackjackContext context, IGameSceneManageable sceneManage, CancellationToken disposeToken)
            : base(
                BlackjackStateType.ChipReady,
                CreateStates   (context, sceneManage, disposeToken),
                CreateNullState(context, disposeToken))
        {
        }

        private static IReadOnlyDictionary<BlackjackStateType, BlackjackStateBase> CreateStates(
            BlackjackContext context, IGameSceneManageable sceneManage, CancellationToken disposeToken)
        {
            var states = new Dictionary<BlackjackStateType, BlackjackStateBase>()
            {
                { BlackjackStateType.ChipReady   , new ChipReadyState   (context) },
                { BlackjackStateType.DealCard    , new DealCardState    (context) },
                { BlackjackStateType.PlayerAction, new PlayerActionState(context) },
                { BlackjackStateType.MatchResult , new MatchResultState (context, sceneManage) },
                { BlackjackStateType.GameResult  , new GameResultState  (context, sceneManage) }
            };
            foreach (var state in states.Values)
            {
                state.RegisterTo(disposeToken);
            }
            return states;
        }

        private static NullState CreateNullState(BlackjackContext context, CancellationToken disposeToken)
        {
            var nullState = new NullState(context);
            nullState.RegisterTo(disposeToken);
            return nullState;
        }
    }
}
