using ChaosJack.Core.Blackjack.Game;
using ChaosJack.Core.Blackjack.Game.History;
using ChaosJack.Core.Blackjack.State;
using ChaosJack.Core.Scene;

namespace ChaosJack.Core.Blackjack
{
    public sealed class BlackjackScene : SceneBase<IBlackjackSceneView>
    {
        private readonly BlackjackStateMachine stateMachine;
        private readonly BlackjackContext      stateContext;

        public BlackjackScene(
            IGameSceneManageable sceneManage,
            IBlackjackSceneView  view,
            GameRule             gameRule,
            ResultHistory        gameResultHistory,
            GameGetReadyContext  getReadyContext)
            : base(view, sceneManage)
        {
            stateContext = new BlackjackContext(view, gameRule, gameResultHistory, ChangeState, getReadyContext, DisposeToken);
            stateMachine = new BlackjackStateMachine(stateContext, sceneManage, DisposeToken);
        }

        public override void Update()
        {
            stateMachine.Update();
        }

        private void ChangeState(BlackjackStateType type)
        {
            LibCore.Debug.Log("ChangeState Type: " + type);
            stateMachine.ChangeState(type);
        }
    }
}
