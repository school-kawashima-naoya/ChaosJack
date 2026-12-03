using ChaosJack.Core.Blackjack.Game;
using ChaosJack.Core.Blackjack.Game.GameJudge;
using ChaosJack.Core.Blackjack.Player;
using ChaosJack.Core.Blackjack.Tests.Fakes;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace ChaosJack.Core.Blackjack.Tests
{
    public class NormalBlackjackJudgeTest
    {
        private NormalBlackjackJudge judge;


        [SetUp]
        public void Setup()
        {
            judge = new NormalBlackjackJudge();
        }

        [Test]
        public void BustPlayers_ShouldBeAllLosers()
        {
            var players = new List<IGamePlayable>
            {
                new FakePlayer(23),
                new FakePlayer(18),
                new FakePlayer(25)
            };

            var result = judge.MatchJudge(players);

            Assert.AreEqual(2, result.Losers.Count);
            Assert.AreEqual(1, result.Winners.Count);

            Assert.AreEqual(0, result.Losers[0].Index);
            Assert.AreEqual(2, result.Losers[1].Index);
        }

        [Test]
        public void WhenNoBust_PlayerFarthestFromLimit_ShouldLose()
        {
            var players = new List<IGamePlayable>
            {
                new FakePlayer(20),
                new FakePlayer(18),
                new FakePlayer(21)
            };

            var result = judge.MatchJudge(players);

            Assert.AreEqual(2, result.Losers.Count);
        }

        [Test]
        public void WhenAllScoresAreEqual_ShouldReturnDraw()
        {
            var players = new List<IGamePlayable>
            {
                new FakePlayer(20),
                new FakePlayer(20),
                new FakePlayer(20)
            };

            var result = judge.MatchJudge(players);

            Assert.AreEqual(0, result.Losers.Count);
            Assert.AreEqual(0, result.Winners.Count);
            Assert.AreEqual(3, result.Drawers.Count);

            Assert.AreEqual(0, result.Drawers[0].Index);
            Assert.AreEqual(1, result.Drawers[1].Index);
            Assert.AreEqual(2, result.Drawers[2].Index);
        }

        [Test]
        public void HighestScorePlayer_ShouldBeWinner()
        {
            var players = new List<IGamePlayable>
            {
                new FakePlayer(19),
                new FakePlayer(17),
                new FakePlayer(21)
            };

            var result = judge.MatchJudge(players);

            Assert.AreEqual(2, result.Losers.Count);
            Assert.AreEqual(1, result.Winners.Count);

            Assert.AreEqual(0, result.Losers[0].Index);
            Assert.AreEqual(1, result.Losers[1].Index);

            Assert.AreEqual(2, result.Winners[0].Index);
        }

        [Test]
        public void TwoAcesAndNine_BeatsTwenty()
        {
            var players = new List<IGamePlayable>
            {
                new FakePlayer(new[] { TestCards.Ace(), TestCards.Ace(), new FakeCard(9) }),
                new FakePlayer(20)
            };

            var result = judge.MatchJudge(players);

            Assert.AreEqual(1, result.Winners.Count);
            Assert.AreEqual(0, result.Winners[0].Index);
        }

        [Test]
        public void Draw_LowerPlayerIsLoser()
        {
            var players = new List<IGamePlayable>
            {
                new FakePlayer(20),
                new FakePlayer(20),
                new FakePlayer(18)
            };

            var result = judge.MatchJudge(players);

            CollectionAssert.AreEqual(new[] { 0, 1 }, result.Drawers.Select(r => r.Index).ToArray());
            CollectionAssert.AreEqual(new[] { 2 }, result.Losers.Select(r => r.Index).ToArray());
        }

        [Test]
        public void DrawWithBust_IsDraw()
        {
            var players = new List<IGamePlayable>
            {
                new FakePlayer(20),
                new FakePlayer(20),
                new FakePlayer(25)
            };

            var result = judge.MatchJudge(players);

            Assert.IsTrue(result.IsDraw());
        }

        [Test]
        public void GameJudge_NoPlayerOutOfChips_GameContinues()
        {
            var players = new List<IGamePlayable>
            {
                new FakePlayer(0, chip: 10),
                new FakePlayer(0, chip: 5)
            };

            Assert.IsFalse(judge.TryGameJudge(players, out _));
        }

        [Test]
        public void GameJudge_PlayerOutOfChips_KeepsSeatIndex()
        {
            var players = new List<IGamePlayable>
            {
                new FakePlayer(0, chip: 10),
                new FakePlayer(0, chip: 0),
                new FakePlayer(0, chip: 5)
            };

            Assert.IsTrue(judge.TryGameJudge(players, out var result));
            CollectionAssert.AreEqual(new[] { 1 }, result.Losers.Select(r => r.Index).ToArray());
            CollectionAssert.AreEqual(new[] { 0, 2 }, result.Winners.Select(r => r.Index).ToArray());
        }
    }
}