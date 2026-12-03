using ChaosJack.Core.Blackjack.Player;
using ChaosJack.Core.Scene;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace ChaosJack.Core.Blackjack.State
{
    public sealed class GameResultState : BlackjackStateBase
    {
        private readonly IGameSceneManageable sceneManage;

        public GameResultState(
            BlackjackContext context,
            IGameSceneManageable sceneManage) : base(context)
        {
            this.sceneManage = sceneManage;
        }

        protected override void DoEnter()
        {
            DoEnterAsync(ExitToken).Forget();
        }

        private async UniTaskVoid DoEnterAsync(CancellationToken token)
        {
            View.MatchResultView.Hide();

            // 結果の枠は 1 位から並んでいるので、チップの多い順に渡す
            IReadOnlyList<IGamePlayable> players = context.Game.InitPlayers.OrderByDescending(player => player.Chip.CurrentValue).ToList();
            await View.GameResultView.ShowAsync(players, token);

            await sceneManage.ChangeSceneAsync(SceneType.Blackjack, SceneType.Boot);
        }
    }
}
