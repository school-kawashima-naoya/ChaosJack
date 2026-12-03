using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.Chips;
using ChaosJack.Core.Blackjack.Player;
using ChaosJack.Core.Blackjack.Tests.Fakes;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace ChaosJack.Core.Blackjack.Tests
{
    public sealed class GamePlayerTest
    {
        private GamePlayer player;

        [SetUp]
        public void Setup()
        {
            player = new GamePlayer(new List<ICard>(), "Player", new FakeArt("player"), new Chip(100), PlayerStyle.Human());
        }

        [Test]
        public void ReceiveCard_AddScore()
        {
            player.ReceiveCard(new FakeCard(10));
            player.ReceiveCard(new FakeCard(5));

            Assert.AreEqual(new CardScore(15), player.Score.Values().Max());
        }

        [Test]
        public void StartMatch_ClearsHandAndKeepsChip()
        {
            player.ReceiveCard(new FakeCard(10));
            player.WinMatch(new Chip(30));

            player.StartMatch();

            Assert.AreEqual(0, player.Cards.Value.Count);
            Assert.AreEqual(new Chip(130), player.Chip.CurrentValue);
        }
    }
}