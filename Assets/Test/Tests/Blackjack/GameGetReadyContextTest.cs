using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.CardDeck;
using ChaosJack.Core.Blackjack.Chips;
using ChaosJack.Core.Blackjack.Player;
using ChaosJack.Core.Blackjack.Player;
using ChaosJack.Core.Blackjack.Tests.Fakes;
using NUnit.Framework;
using R3;
using System;
using System.Collections.Generic;

namespace ChaosJack.Core.Blackjack.Tests
{
    public sealed class GameGetReadyContextTest
    {
        private GameGetReadyContext context;
        private int completeCount;

        [SetUp]
        public void SetUp()
        {
            var dealer = new DealerPlayer(new List<ICard>(), "Dealer", new FakeArt("dealer"), new Chip(100), PlayerStyle.NormalDealer(new CardScore(17)), new FakeRandomSource());
            var deck   = new NormalCardDeck(new List<ICard> { new FakeCard(5) }, null);
            context = new GameGetReadyContext(
                new IGamePlayable[] { new FakePlayer(0, chip: 100) },
                new IGamePlayableDealer[] { dealer },
                new ICardDeck[] { deck });

            completeCount = 0;
            context.OnReadyStateCompleted.Subscribe(_ => completeCount++);
        }

        [Test]
        public void BeforeSelect_ReadingSelection_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => _ = context.CurrentSelectCardDeck);
            Assert.Throws<InvalidOperationException>(() => _ = context.DealerPlayer);
        }

        [Test]
        public void SelectCardDeckOnly_DoesNotComplete()
        {
            context.SelectCardDeck(context.SelectableCardDecks[0]);

            Assert.AreEqual(0, completeCount);
        }

        [Test]
        public void SelectDealerPlayerOnly_DoesNotComplete()
        {
            context.SelectDealerPlayer(context.SelectableDealerPlayers[0]);

            Assert.AreEqual(0, completeCount);
        }

        [Test]
        public void SelectBoth_Completes()
        {
            context.SelectCardDeck(context.SelectableCardDecks[0]);
            context.SelectDealerPlayer(context.SelectableDealerPlayers[0]);

            Assert.AreEqual(1, completeCount);
            Assert.AreSame(context.SelectableCardDecks[0], context.CurrentSelectCardDeck);
            Assert.AreSame(context.SelectableDealerPlayers[0], context.DealerPlayer);
            Assert.AreEqual(1, context.Players.Count);
        }
    }
}
