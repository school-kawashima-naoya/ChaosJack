using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.CardDeck;
using ChaosJack.Core.Blackjack.Tests.Fakes;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace ChaosJack.Core.Blackjack.Tests
{
    public sealed class NormalCardDeckTest
    {
        private static NormalCardDeck CreateDeck(params int[] scores)
        {
            var cards = new List<ICard>();
            foreach (var score in scores)
            {
                cards.Add(new FakeCard(score));
            }
            return new NormalCardDeck(cards, null);
        }

        [Test]
        public void DrawCard_RemovesCardFromDeck()
        {
            var deck = CreateDeck(1, 2, 3);

            deck.DrawCard(1);

            Assert.AreEqual(2, deck.Cards.Count);
        }

        [Test]
        public void DrawCard_EmptyDeck_Throws()
        {
            var deck = CreateDeck();

            Assert.Throws<InvalidOperationException>(() => deck.DrawCard(0));
        }

        [Test]
        public void DrawCard_AfterLastCard_Throws()
        {
            var deck = CreateDeck(1);
            deck.DrawCard(0);

            Assert.Throws<InvalidOperationException>(() => deck.DrawCard(0));
        }

        [Test]
        public void ResetClone_RestoresDrawnCards()
        {
            var deck = CreateDeck(1, 2, 3);
            deck.DrawCard(0);

            var clone = deck.ResetClone();

            Assert.AreEqual(3, clone.Cards.Count);
        }
    }
}
