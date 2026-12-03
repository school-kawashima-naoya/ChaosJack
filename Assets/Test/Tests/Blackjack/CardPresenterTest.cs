using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.Tests.Fakes;
using NUnit.Framework;

namespace ChaosJack.Core.Blackjack.Tests
{
    public sealed class CardPresenterTest
    {
        private static readonly FakeArt Front = new("front");
        private static readonly FakeArt Back  = new("back");

        private static NormalCard Card(bool isFaceDown)
        {
            var card = new NormalCard(new CardScore(1), Front, Back);
            if (isFaceDown)
            {
                card.TurnOver();
            }
            return card;
        }

        [Test]
        public void New_FaceUpCard_ShowsFrontArt()
        {
            var view = new FakeCardView();

            using var presenter = new CardPresenter(Card(isFaceDown: false), view);

            Assert.AreSame(Front, view.ShownArt);
            CollectionAssert.IsEmpty(view.TurnedOverArts);
        }

        [Test]
        public void New_FaceDownCard_ShowsBackArt()
        {
            var view = new FakeCardView();

            using var presenter = new CardPresenter(Card(isFaceDown: true), view);

            Assert.AreSame(Back, view.ShownArt);
        }

        [Test]
        public void TurnOver_FaceDownCard_TurnsOverToFrontArt()
        {
            var card = Card(isFaceDown: true);
            var view = new FakeCardView();
            using var presenter = new CardPresenter(card, view);

            card.TurnOver();

            CollectionAssert.AreEqual(new[] { Front }, view.TurnedOverArts);
        }

        [Test]
        public void TurnOver_AfterDispose_DoesNotReachView()
        {
            var card = Card(isFaceDown: false);
            var view = new FakeCardView();
            new CardPresenter(card, view).Dispose();

            card.TurnOver();

            CollectionAssert.IsEmpty(view.TurnedOverArts);
        }
    }
}
