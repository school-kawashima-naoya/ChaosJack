using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.CardDealer;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;

namespace ChaosJack.Core.Blackjack.Tests.Fakes
{
    /// <summary>
    /// 配る演出の代わり。配った相手の番号を記録する
    /// </summary>
    public sealed class FakeCardDealPerformance : ICardDealPerformance
    {
        private readonly Queue<UniTaskCompletionSource> playing = new();

        public List<int> DealtIndexes { get; } = new();

        /// <summary>true のあいだは、演出を CompleteNext() まで終わらせない。false ならすぐ終わる</summary>
        public bool WaitsForComplete { get; set; }

        public UniTask PlayAsync(int playerIndex, ICard card, CancellationToken token)
        {
            DealtIndexes.Add(playerIndex);
            if (!WaitsForComplete)
                return UniTask.CompletedTask;

            var source = new UniTaskCompletionSource();
            playing.Enqueue(source);
            return source.Task;
        }

        public void CompleteNext() => playing.Dequeue().TrySetResult();
    }
}
