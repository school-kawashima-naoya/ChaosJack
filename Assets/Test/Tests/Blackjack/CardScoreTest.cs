using ChaosJack.Core.Blackjack.Card;
using NUnit.Framework;

namespace ChaosJack.Core.Blackjack.Tests
{
    public sealed class CardScoreTest
    {
        private CardScore initScore;


        [SetUp]
        public void SetUp()
        {
            initScore = new CardScore(0);
        }

        [TestCase(10)]
        [TestCase(30)]
        [TestCase(100)]
        public void AddCardScore(int value)
        {
            Assert.AreEqual(new CardScore(value), initScore + new CardScore(value));
        }

        [TestCase(10)]
        [TestCase(30)]
        [TestCase(100)]
        public void MinusCardScore(int value)
        {
            Assert.AreEqual(new CardScore(-value), initScore - new CardScore(value));
        }
    }
}