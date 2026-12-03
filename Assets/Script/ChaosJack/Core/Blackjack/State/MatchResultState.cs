using ChaosJack.Core.Scene;
using Cysharp.Threading.Tasks;
using R3;

namespace ChaosJack.Core.Blackjack.State
{
    public sealed class MatchResultState : BlackjackStateBase
    {
        private readonly IGameSceneManageable sceneManage;

        public MatchResultState(BlackjackContext context, IGameSceneManageable sceneManage) : base(context)
        {
            this.sceneManage = sceneManage;
        }

        protected override void DoEnter()
        {
            SubscribeViewEventToModel();
        }

        private void SubscribeViewEventToModel()
        {
            // どちらかのボタンが押されたら、行き先のシーンに 1 回だけ切り替える (続けて押しても 2 回目は無視する)
            Observable.Merge(
                    View.MatchResultView.OnClickTitleButton   .Select(_ => SceneType.Boot     ),
                    View.MatchResultView.OnClickNextGameButton.Select(_ => SceneType.Blackjack))
                .Take(1)
                .Subscribe(nextScene =>
                {
                    sceneManage.ChangeSceneAsync(SceneType.Blackjack, nextScene).Forget();
                }).RegisterTo(ExitToken);
        }
    }
}
