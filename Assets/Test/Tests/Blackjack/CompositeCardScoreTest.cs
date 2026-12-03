using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.Tests.Fakes;
using NUnit.Framework;

namespace ChaosJack.Core.Blackjack.Tests
{
    public sealed class CompositeCardScoreTest
    {
        private static CompositeCardScore ScoreOf(params ICard[] cards)
        {
            var score = new CompositeCardScore();
            foreach (var card in cards)
            {
                card.CompositeScore(score);
            }
            return score;
        }

        [Test]
        public void OneAce_CanBe1Or11()
        {
            var score = ScoreOf(TestCards.Ace());

            CollectionAssert.AreEquivalent(new[] { new CardScore(1), new CardScore(11) }, score.Values());
        }

        [Test]
        public void TwoAces_CanBe12()
        {
            var score = ScoreOf(TestCards.Ace(), TestCards.Ace());

            CollectionAssert.Contains(score.Values(), new CardScore(12));
        }

        [Test]
        public void TwoAcesAndNine_CanBe21()
        {
            var score = ScoreOf(TestCards.Ace(), TestCards.Ace(), new FakeCard(9));

            CollectionAssert.Contains(score.Values(), new CardScore(21));
        }

        // 判定に使う値 (Values) と表示に使う値 (VisibleScores) が食い違わないこと
        [Test]
        public void Values_SameAsVisibleScores_WhenNoCardIsFaceDown()
        {
            var score = ScoreOf(TestCards.Ace(), TestCards.Ace(), new FakeCard(9));

            CollectionAssert.AreEquivalent(score.VisibleScores(), score.Values());
        }

        [Test]
        public void FaceDownCard_InValuesButNotInVisibleScores()
        {
            var score = ScoreOf(new FakeCard(10), new FakeCard(5, isFaceDown: true));

            CollectionAssert.AreEquivalent(new[] { new CardScore(15) }, score.Values());
            CollectionAssert.AreEquivalent(new[] { new CardScore(10) }, score.VisibleScores());
        }
    }
}
