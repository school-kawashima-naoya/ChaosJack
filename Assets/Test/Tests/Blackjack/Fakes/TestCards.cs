using ChaosJack.Core.Blackjack.Card;

namespace ChaosJack.Core.Blackjack.Tests.Fakes
{
    /// <summary>
    /// テストで使う本物のカード
    /// </summary>
    public static class TestCards
    {
        /// <summary>1 にも 11 にもなる A。ゲームのデータと同じく、基本点 1 に 10 を足せる</summary>
        public static ICard Ace()
        {
            return new AdditionScoreCard(new CardScore(1), new[] { new CardScore(10) }, null, null);
        }
    }
}
