using ChaosJack.Core.Blackjack.Player;
using Cysharp.Threading.Tasks;
using R3;
using System.Threading;

namespace ChaosJack.Core.Blackjack.Game
{
    /// <summary>
    /// 人が操作するプレイヤーの行動を、画面のボタンから受け取る。ボタンは行動を待っている間だけ出す
    /// </summary>
    public sealed class PlayerActionPresenter : IPlayerActionInput
    {
        private readonly INormalGameActionView view;

        public PlayerActionPresenter(INormalGameActionView view)
        {
            this.view = view;
        }

        public async UniTask<PlayerAction> WaitActionAsync(IGamePlayable player, CancellationToken token)
        {
            using var trackMaxBet = player.Chip.Subscribe(chip => view.BetActionView.SetMaxBet(chip));
            view.Show();

            var action = await Observable.Merge(
                    view.OnHit  .Select(_ => (PlayerAction)new PlayerAction.Hit()),
                    view.OnStand.Select(_ => (PlayerAction)new PlayerAction.Stand()),
                    view.BetActionView.OnBet.Select(chip => (PlayerAction)new PlayerAction.Bet(chip)))
                .FirstAsync(token);

            view.Hide();
            return action;
        }
    }
}
