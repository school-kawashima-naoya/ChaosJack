using ChaosJack.Core.Blackjack.Card;
using System.Linq;

namespace ChaosJack.Core.Blackjack.Game
{
    public static class BlackjackRule
    {
        public static readonly CardScore BlackjackScore = new(21);

        public static bool IsBust(CardScore score) => score > BlackjackScore;

        /// <summary>
        /// 取りうる点数のどれを選んでもバーストするか
        /// </summary>
        public static bool IsBust(CompositeCardScore score) => IsBust(score.Values().Min());

        /// <summary>
        /// バーストしない点数のうち一番大きいもの。どれもバーストするなら一番小さいもの
        /// </summary>
        public static CardScore BestScore(CompositeCardScore score)
        {
            var values = score.Values();
            return IsBust(score)
                ? values.Min()
                : values.Where(value => !IsBust(value)).Max();
        }
    }
}
