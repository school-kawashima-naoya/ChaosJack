using ChaosJack.Core.Blackjack.Chips;
using ChaosJack.Core.Blackjack.Player;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;

namespace ChaosJack.Core.Blackjack.Tests.Fakes
{
    /// <summary>
    /// 画面のボタンの代わりに、テストから行動を返す入力
    /// </summary>
    public sealed class FakeActionInput : IPlayerActionInput
    {
        private UniTaskCompletionSource<PlayerAction> waiting;

        /// <summary>WaitActionAsync が呼ばれた回数</summary>
        public int WaitCount { get; private set; }
        public bool IsWaiting => waiting != null;

        public UniTask<PlayerAction> WaitActionAsync(IGamePlayable player, CancellationToken token)
        {
            WaitCount++;
            waiting = new UniTaskCompletionSource<PlayerAction>();
            return waiting.Task;
        }

        public void Hit()         => Answer(new PlayerAction.Hit());
        public void Stand()       => Answer(new PlayerAction.Stand());
        public void Bet(int chip) => Answer(new PlayerAction.Bet(new Chip(chip)));

        private void Answer(PlayerAction action)
        {
            if (waiting == null)
                throw new InvalidOperationException("行動を待っていないときに答えた");

            // 答えるとゲームがその場で進み、次の WaitActionAsync が呼ばれることがあるので、先に外しておく
            var current = waiting;
            waiting = null;
            current.TrySetResult(action);
        }
    }
}
