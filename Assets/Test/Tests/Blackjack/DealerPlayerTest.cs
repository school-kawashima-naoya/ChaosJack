using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.Chips;
using ChaosJack.Core.Blackjack.Player;
using ChaosJack.Core.Blackjack.Tests.Fakes;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace ChaosJack.Core.Blackjack.Tests
{
    public sealed class DealerPlayerTest
    {
        private static DealerPlayer CreateDealer(PlayerStyle style, params ICard[] initCards)
        {
            return new DealerPlayer(new List<ICard>(initCards), "Dealer", new FakeArt("dealer"), new Chip(100), style, new FakeRandomSource());
        }

        private static DealerPlayer CreateDealer(params ICard[] initCards)
            => CreateDealer(PlayerStyle.NormalDealer(new CardScore(17)), initCards);

        private static DealerPlayer CreateAutoDealer(params ICard[] initCards)
            => CreateDealer(PlayerStyle.AutoDealer(new CardScore(17)), initCards);

        private static DealerPlayer CreateInitMinusDealer(params ICard[] initCards)
            => CreateDealer(PlayerStyle.InitMinusDealer(new CardScore(-10), new CardScore(19), 3), initCards);

        private static PlayerAction DecideAction(DealerPlayer dealer)
            => dealer.DecideActionAsync(null, CancellationToken.None).GetAwaiter().GetResult();

        [Test]
        public void DealerScore_AddCard()
        {
            var dealer = CreateDealer();

            dealer.ReceiveCard(new FakeCard(10));
            dealer.ReceiveCard(new FakeCard(6));

            Assert.AreEqual(new CardScore(16), dealer.Score.Values().Max());
        }

        [Test]
        public void FirstCard_IsDealtFaceUp()
        {
            var dealer = CreateDealer();

            Assert.IsFalse(dealer.IsTurnOverDealCard);
        }

        [Test]
        public void SecondCard_IsDealtFaceDownBeforeTurn()
        {
            var dealer = CreateDealer(new FakeCard(10));

            Assert.IsTrue(dealer.IsTurnOverDealCard);
        }

        [Test]
        public void AfterStartTurn_CardsAreDealtFaceUp()
        {
            var dealer = CreateDealer(new FakeCard(10), new FakeCard(5));

            dealer.StartTurn(new Chip(0));

            Assert.IsFalse(dealer.IsTurnOverDealCard);
        }

        [Test]
        public void StartTurn_RevealsFaceDownCard()
        {
            var dealer = CreateDealer();
            dealer.ReceiveCard(new FakeCard(10));
            dealer.ReceiveCard(new FakeCard(5, isFaceDown: true));
            CollectionAssert.AreEquivalent(new[] { new CardScore(10) }, dealer.Score.VisibleScores());

            dealer.StartTurn(new Chip(0));

            CollectionAssert.AreEquivalent(new[] { new CardScore(15) }, dealer.Score.VisibleScores());
        }

        // 伏せて配られたカードがなければ、手番が来ても表のカードを裏にしない
        [Test]
        public void StartTurn_WithFaceUpInitCards_KeepsThemFaceUp()
        {
            var dealer = CreateDealer(new FakeCard(10), new FakeCard(5));

            dealer.StartTurn(new Chip(0));

            CollectionAssert.AreEquivalent(new[] { new CardScore(15) }, dealer.Score.VisibleScores());
        }

        [Test]
        public void DecideAction_Under17_Hits()
        {
            var dealer = CreateDealer(new FakeCard(10), new FakeCard(6));

            var action = DecideAction(dealer);

            Assert.IsInstanceOf<PlayerAction.Hit>(action);
        }

        [Test]
        public void DecideAction_At17_Stands()
        {
            var dealer = CreateDealer(new FakeCard(10), new FakeCard(7));

            var action = DecideAction(dealer);

            Assert.IsInstanceOf<PlayerAction.Stand>(action);
        }

        // ディーラーは胴元なので、チップは持ち越さずに最初の額へ戻す
        [Test]
        public void StartMatch_ResetsChipToInitial()
        {
            var dealer = CreateDealer();
            dealer.WinMatch(new Chip(30));

            dealer.StartMatch();

            Assert.AreEqual(new Chip(100), dealer.Chip.CurrentValue);
        }

        [Test]
        public void StartMatch_AfterTurn_DealsSecondCardFaceDownAgain()
        {
            var dealer = CreateDealer();
            dealer.ReceiveCard(new FakeCard(10));
            dealer.ReceiveCard(new FakeCard(5, isFaceDown: true));
            dealer.StartTurn(new Chip(0));

            dealer.StartMatch();
            dealer.ReceiveCard(new FakeCard(10));

            Assert.AreEqual(1, dealer.Cards.Value.Count);
            Assert.IsTrue(dealer.IsTurnOverDealCard);
        }

        // A は 1 にも 11 にもなる。11 と数えるとバーストするなら 1 と数える
        [Test]
        public void DecideAction_WhenHighValueBusts_UsesLowValue()
        {
            var dealer = CreateAutoDealer(TestCards.Ace(), new FakeCard(6), new FakeCard(5));

            Assert.IsInstanceOf<PlayerAction.Hit>(DecideAction(dealer));
        }

        [Test]
        public void DecideAction_AceAndSix_StandsAt17()
        {
            var dealer = CreateDealer(TestCards.Ace(), new FakeCard(6));

            Assert.IsInstanceOf<PlayerAction.Stand>(DecideAction(dealer));
        }

        [Test]
        public void InfiniteActionDealer_AlwaysHits()
        {
            var dealer = CreateDealer(PlayerStyle.InfiniteActionDealer(), new FakeCard(10), new FakeCard(10));

            Assert.IsInstanceOf<PlayerAction.Hit>(DecideAction(dealer));
        }

        [Test]
        public void AutoDealer_StartMatch_ClearsHandAndKeepsChip()
        {
            var dealer = CreateAutoDealer();
            dealer.ReceiveCard(new FakeCard(10, isFaceDown: true));
            dealer.StartTurn(new Chip(0));
            dealer.WinMatch(new Chip(5));

            dealer.StartMatch();

            Assert.AreEqual(0, dealer.Cards.Value.Count);
            Assert.IsTrue(dealer.IsTurnOverDealCard);
            Assert.AreEqual(new Chip(105), dealer.Chip.CurrentValue);
        }

        [Test]
        public void InitMinusDealer_StartsFromInitScore()
        {
            var dealer = CreateInitMinusDealer();

            CollectionAssert.AreEquivalent(new[] { new CardScore(-10) }, dealer.Score.Values());
        }

        [Test]
        public void InitMinusDealer_ReceiveCard_AddsToInitScore()
        {
            var dealer = CreateInitMinusDealer();

            dealer.ReceiveCard(new FakeCard(10));

            CollectionAssert.AreEquivalent(new[] { new CardScore(0) }, dealer.Score.Values());
        }

        [Test]
        public void InitMinusDealer_StartTurn_TurnsFaceDownCardsUp()
        {
            var dealer = CreateInitMinusDealer();
            var card   = new FakeCard(10, isFaceDown: true);
            dealer.ReceiveCard(card);

            dealer.StartTurn(new Chip(0));

            Assert.IsFalse(card.IsFaceDown.CurrentValue);
        }

        [Test]
        public void InitMinusDealer_StartTurn_BetsRequireChipTimesMultiplier()
        {
            var dealer = CreateInitMinusDealer();

            dealer.StartTurn(new Chip(5));

            Assert.AreEqual(new Chip(85), dealer.Chip.CurrentValue);
        }

        [Test]
        public void InitMinusDealer_StartMatch_StartsWithInitCardsAndKeepsChip()
        {
            var dealer = CreateInitMinusDealer(new FakeCard(3));
            dealer.ReceiveCard(new FakeCard(10));
            dealer.WinMatch(new Chip(30));

            dealer.StartMatch();

            Assert.AreEqual(1, dealer.Cards.Value.Count);
            CollectionAssert.AreEquivalent(new[] { new CardScore(-7) }, dealer.Score.Values());
            Assert.AreEqual(new Chip(130), dealer.Chip.CurrentValue);
        }

        [Test]
        public void InitMinusDealer_StartTurn_KeepsFaceUpInitCardsFaceUp()
        {
            var dealer = CreateInitMinusDealer(new FakeCard(3));

            dealer.StartTurn(new Chip(0));

            CollectionAssert.AreEquivalent(new[] { new CardScore(3) }, dealer.Score.VisibleScores());
        }
    }
}
