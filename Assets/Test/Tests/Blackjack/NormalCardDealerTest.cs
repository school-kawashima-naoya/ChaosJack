using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.CardDealer;
using ChaosJack.Core.Blackjack.CardDeck;
using ChaosJack.Core.Blackjack.Tests.Fakes;
using NUnit.Framework;
using System.Linq;

namespace ChaosJack.Core.Blackjack.Tests
{
    public sealed class NormalCardDealerTest
    {
        private NormalCardDeck deck;

        [SetUp]
        public void SetUp()
        {
            deck = new NormalCardDeck(new ICard[] { new FakeCard(1), new FakeCard(2), new FakeCard(3) }, null);
        }

        private static NormalCardDealer Dealer(params int[] drawIndexes)
        {
            return new NormalCardDealer(null, new FakeRandomSource(drawIndexes));
        }

        private static CardScore ScoreOf(ICard card)
        {
            return new FakePlayer(new[] { card }).Score.Values().Single();
        }

        [Test]
        public void DrawCardFor_DrawsOneCardFromDeck()
        {
            Dealer().DrawCardFor(new FakeCardDealReceivable(), deck);

            Assert.AreEqual(2, deck.Cards.Count);
        }

        [Test]
        public void DrawCardFor_DrawsCardAtRandomIndex()
        {
            var dealer   = Dealer(1, 1);
            var receiver = new FakeCardDealReceivable();

            var first  = dealer.DrawCardFor(receiver, deck);
            var second = dealer.DrawCardFor(receiver, deck);

            Assert.AreEqual(new CardScore(2), ScoreOf(first));
            Assert.AreEqual(new CardScore(3), ScoreOf(second));
        }

        [Test]
        public void DrawCardFor_AsksRandomWithinRemainingCards()
        {
            var random   = new FakeRandomSource();
            var dealer   = new NormalCardDealer(null, random);
            var receiver = new FakeCardDealReceivable();

            dealer.DrawCardFor(receiver, deck);
            dealer.DrawCardFor(receiver, deck);

            CollectionAssert.AreEqual(new[] { 3, 2 }, random.RequestedMaxes);
        }

        // 引いたカードを渡すのは呼んだ側。配り手は手札に入れない
        [Test]
        public void DrawCardFor_DoesNotHandCardToReceiver()
        {
            var receiver = new FakeCardDealReceivable();

            Dealer().DrawCardFor(receiver, deck);

            Assert.AreEqual(0, receiver.ReceivedCards.Count);
        }

        [Test]
        public void DrawCardFor_TurnOverDealCard_ReturnsFaceDownCard()
        {
            var receiver = new FakeCardDealReceivable { IsTurnOverDealCard = true };

            var card = (FakeCard)Dealer().DrawCardFor(receiver, deck);

            Assert.IsTrue(card.IsFaceDown.CurrentValue);
        }

        [Test]
        public void DrawCardFor_ReturnsFaceUpCard()
        {
            var card = (FakeCard)Dealer().DrawCardFor(new FakeCardDealReceivable(), deck);

            Assert.IsFalse(card.IsFaceDown.CurrentValue);
        }
    }
}
