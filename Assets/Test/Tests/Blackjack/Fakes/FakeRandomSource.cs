using ChaosJack.Core.Blackjack.CardDealer;
using System.Collections.Generic;

namespace ChaosJack.Core.Blackjack.Tests.Fakes
{
    /// <summary>
    /// 決めておいた数を順に返すテスト用の乱数。使い切ったあとは 0 を返す
    /// </summary>
    public sealed class FakeRandomSource : IRandomSource
    {
        private readonly Queue<int> values;
        private readonly List<int> requestedMaxes = new();

        public FakeRandomSource(params int[] values)
        {
            this.values = new Queue<int>(values);
        }

        /// <summary>Next に渡された上限を、呼ばれた順に並べたもの</summary>
        public IReadOnlyList<int> RequestedMaxes => requestedMaxes;

        public int Next(int maxExclusive)
        {
            requestedMaxes.Add(maxExclusive);
            return values.Count > 0 ? values.Dequeue() : 0;
        }
    }
}
