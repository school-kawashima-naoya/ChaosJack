using System;

namespace ChaosJack.Core.Blackjack.CardDealer
{
    public sealed class SystemRandomSource : IRandomSource
    {
        // 同じ時刻に作った Random は同じ並びを返すので、1 つを使い回す
        public static readonly SystemRandomSource Shared = new();

        private readonly Random random = new();

        private SystemRandomSource()
        {
        }

        public int Next(int maxExclusive) => random.Next(maxExclusive);
    }
}
