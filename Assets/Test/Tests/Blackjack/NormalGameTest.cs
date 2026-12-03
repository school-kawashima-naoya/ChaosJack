using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.CardDealer;
using ChaosJack.Core.Blackjack.CardDeck;
using ChaosJack.Core.Blackjack.Chips;
using ChaosJack.Core.Blackjack.Game;
using ChaosJack.Core.Blackjack.Game.GameJudge;
using ChaosJack.Core.Blackjack.Player;
using ChaosJack.Core.Blackjack.Tests.Fakes;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using R3;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace ChaosJack.Core.Blackjack.Tests
{
    public sealed class NormalGameTest
    {
        private CancellationTokenSource disposeGame;
        private FakeActionInput         input;
        private FakeCardDealPerformance performance;

        [SetUp]
        public void SetUp()
        {
            disposeGame = new CancellationTokenSource();
            input       = new FakeActionInput();
            performance = new FakeCardDealPerformance();
        }

        [TearDown]
        public void TearDown()
        {
            disposeGame.Cancel();
            disposeGame.Dispose();
        }

        private static FakePlayer Player(int score) => new(score, chip: 100);

        private NormalGame CreateGame(IReadOnlyList<IGamePlayable> players, params ICard[] dealCards)
        {
            return CreateGame(players, new FakeCardDealer(dealCards), Deck());
        }

        private NormalGame CreateGame(IReadOnlyList<IGamePlayable> players, ICardDealer cardDealer, ICardDeck cardDeck)
        {
            return new NormalGame(players, new GameRule(new Chip(5)), cardDealer, cardDeck, new NormalBlackjackJudge(), input, performance, disposeGame.Token);
        }

        private static List<GameResult> RecordMatchResults(IGame game)
        {
            var results = new List<GameResult>();
            game.OnMatchCompleted.Subscribe(result => results.Add(result));
            return results;
        }

        // 全員から参加のチップを 5 枚ずつ集め、番が来た人は全員スタンドする
        private void PlayMatchAllStand(IReadOnlyList<IGamePlayable> players)
        {
            var game = CreateGame(players);
            game.StartChipReady();
            game.PlayMatchAsync(disposeGame.Token).Forget();
            while (input.IsWaiting)
            {
                input.Stand();
            }
        }

        private static void AssertChips(IEnumerable<IGamePlayable> players, params int[] expected)
        {
            CollectionAssert.AreEqual(
                expected.Select(amount => new Chip(amount)).ToArray(),
                players.Select(player => player.Chip.CurrentValue).ToArray());
        }

        private static NormalCardDeck Deck(params int[] values)
        {
            return new NormalCardDeck(values.Select(value => (ICard)new FakeCard(value)).ToList(), null);
        }

        // 山札の上から順に配る配り手
        private static NormalCardDealer TopCardDealer() => new(null, new FakeRandomSource());

        [Test]
        public void DealInitialCards_DealsTwoCardsEachInTurn()
        {
            var first  = Player(0);
            var second = Player(0);
            var deck   = Deck(1, 2, 3, 4, 5, 6);
            var game   = CreateGame(new[] { first, second }, TopCardDealer(), deck);

            game.DealInitialCardsAsync(disposeGame.Token).Forget();

            CollectionAssert.AreEqual(new[] { 0, 1, 0, 1 }, performance.DealtIndexes);
            CollectionAssert.AreEquivalent(new[] { new CardScore(1 + 3) }, first .Score.Values());
            CollectionAssert.AreEquivalent(new[] { new CardScore(2 + 4) }, second.Score.Values());
            Assert.AreEqual(2, deck.Cards.Count);
        }

        [Test]
        public void DealInitialCards_HandsCardAfterPerformance()
        {
            var first  = Player(0);
            var second = Player(0);
            var game   = CreateGame(new[] { first, second }, TopCardDealer(), Deck(1, 2, 3, 4));
            performance.WaitsForComplete = true;

            game.DealInitialCardsAsync(disposeGame.Token).Forget();

            CollectionAssert.AreEqual(new[] { 0 }, performance.DealtIndexes);
            Assert.AreEqual(0, first.Cards.Value.Count);

            performance.CompleteNext();

            Assert.AreEqual(1, first.Cards.Value.Count);
            CollectionAssert.AreEqual(new[] { 0, 1 }, performance.DealtIndexes);
        }

        [Test]
        public void StartMatch_FirstPlayerStartsTurn()
        {
            var first  = Player(10);
            var second = Player(10);
            var game   = CreateGame(new[] { first, second });

            game.PlayMatchAsync(disposeGame.Token).Forget();

            Assert.AreEqual(1, first .StartTurnCount);
            Assert.AreEqual(0, second.StartTurnCount);
            Assert.AreEqual(1, input.WaitCount);
        }

        [Test]
        public void Stand_NextPlayerStartsTurnWithMaxBet()
        {
            var first  = Player(10);
            var second = Player(10);
            var game   = CreateGame(new[] { first, second });
            game.StartChipReady();
            game.PlayMatchAsync(disposeGame.Token).Forget();

            input.Stand();

            Assert.AreEqual(1, second.StartTurnCount);
            Assert.AreEqual(new Chip(5), second.LastRequireChip);
        }

        [Test]
        public void PlayMatch_NotifiesTurnStartedInSeatOrder()
        {
            var first   = Player(10);
            var second  = Player(10);
            var game    = CreateGame(new[] { first, second });
            var started = new List<IGamePlayable>();
            game.OnTurnStarted.Subscribe(player => started.Add(player));
            game.PlayMatchAsync(disposeGame.Token).Forget();

            input.Stand();

            CollectionAssert.AreEqual(new IGamePlayable[] { first, second }, started);
        }

        [Test]
        public void LastPlayerStands_CompletesMatch()
        {
            var game    = CreateGame(new[] { Player(20), Player(18) });
            var results = RecordMatchResults(game);
            game.PlayMatchAsync(disposeGame.Token).Forget();

            input.Stand();
            Assert.AreEqual(0, results.Count);

            input.Stand();
            Assert.AreEqual(1, results.Count);
            Assert.AreEqual(0, results[0].Winners.Single().Index);
        }

        [Test]
        public void Hit_ReceivesCardAndKeepsTurn()
        {
            var first   = Player(10);
            var second  = Player(10);
            var game    = CreateGame(new[] { first, second }, new FakeCard(5));
            var results = RecordMatchResults(game);
            game.PlayMatchAsync(disposeGame.Token).Forget();

            input.Hit();

            CollectionAssert.AreEquivalent(new[] { new CardScore(15) }, first.Score.Values());
            Assert.AreEqual(0, second.StartTurnCount);
            Assert.AreEqual(2, input.WaitCount);
            Assert.AreEqual(0, results.Count);
        }

        [Test]
        public void Hit_HandsCardAfterPerformance()
        {
            var first = Player(10);
            var game  = CreateGame(new[] { first, Player(10) }, new FakeCard(5));
            performance.WaitsForComplete = true;
            game.PlayMatchAsync(disposeGame.Token).Forget();

            input.Hit();

            CollectionAssert.AreEquivalent(new[] { new CardScore(10) }, first.Score.Values());
            Assert.AreEqual(1, input.WaitCount);

            performance.CompleteNext();

            CollectionAssert.AreEquivalent(new[] { new CardScore(15) }, first.Score.Values());
            Assert.AreEqual(2, input.WaitCount);
        }

        [Test]
        public void HitToBust_CompletesMatchAtOnce()
        {
            var first   = Player(15);
            var second  = Player(10);
            var game    = CreateGame(new[] { first, second }, new FakeCard(10));
            var results = RecordMatchResults(game);
            game.PlayMatchAsync(disposeGame.Token).Forget();

            input.Hit();

            Assert.AreEqual(1, results.Count);
            CollectionAssert.AreEqual(new[] { 0 }, results[0].Losers.Select(r => r.Index).ToArray());
            Assert.AreEqual(0, second.StartTurnCount);
        }

        // バーストを知らせてから勝負の結果を出す
        [Test]
        public void HitToBust_NotifiesBustBeforeMatchCompleted()
        {
            var first   = Player(15);
            var game    = CreateGame(new[] { first, Player(10) }, new FakeCard(10));
            var results = RecordMatchResults(game);
            IGamePlayable bustPlayer    = null;
            var           resultsAtBust = -1;
            game.OnBust.Subscribe(player =>
            {
                bustPlayer    = player;
                resultsAtBust = results.Count;
            });
            game.PlayMatchAsync(disposeGame.Token).Forget();

            input.Hit();

            Assert.AreSame(first, bustPlayer);
            Assert.AreEqual(0, resultsAtBust);
            Assert.AreEqual(1, results.Count);
        }

        [Test]
        public void AllStand_DoesNotNotifyBust()
        {
            var game  = CreateGame(new[] { Player(20), Player(18) });
            var busts = new List<IGamePlayable>();
            game.OnBust.Subscribe(player => busts.Add(player));
            game.PlayMatchAsync(disposeGame.Token).Forget();

            input.Stand();
            input.Stand();

            CollectionAssert.IsEmpty(busts);
        }

        [Test]
        public void AutoPlayer_ActsWithoutWaitingForInput()
        {
            var first   = Player(18);
            var auto    = new FakePlayer(20, chip: 100, autoAction: () => new PlayerAction.Stand());
            var game    = CreateGame(new[] { first, auto });
            var results = RecordMatchResults(game);
            game.PlayMatchAsync(disposeGame.Token).Forget();

            input.Stand();

            Assert.AreEqual(1, auto.StartTurnCount);
            Assert.AreEqual(1, input.WaitCount);
            Assert.AreEqual(1, results.Count);
        }

        // 賭けても番は終わらず、次の行動を待つ
        [Test]
        public void Bet_PaysFromCurrentPlayerAndKeepsTurn()
        {
            var first  = Player(10);
            var second = Player(10);
            var game   = CreateGame(new[] { first, second });
            game.PlayMatchAsync(disposeGame.Token).Forget();

            input.Bet(10);
            Assert.AreEqual(0, second.StartTurnCount);

            input.Stand();
            input.Bet(20);

            AssertChips(new[] { first, second }, 90, 80);
            Assert.AreEqual(new Chip(30), game.BetChip.CurrentValue);
        }

        [Test]
        public void CompletedMatch_StopsWaitingForInput()
        {
            var game = CreateGame(new[] { Player(20), Player(18) });
            game.PlayMatchAsync(disposeGame.Token).Forget();

            input.Stand();
            input.Stand();

            Assert.AreEqual(2, input.WaitCount);
            Assert.IsFalse(input.IsWaiting);
        }

        // 番が来た時点でもうバーストしていれば、行動を待たずに勝負を終える
        [Test]
        public void BustAtTurnStart_CompletesMatchWithoutWaiting()
        {
            var bust    = Player(25);
            var game    = CreateGame(new[] { Player(18), bust });
            var results = RecordMatchResults(game);
            game.PlayMatchAsync(disposeGame.Token).Forget();

            input.Stand();

            Assert.AreEqual(1, bust.StartTurnCount);
            Assert.AreEqual(1, input.WaitCount);
            Assert.AreEqual(1, results.Count);
        }

        [Test]
        public void PlayMatch_ReturnsMatchResultWithoutGameOver()
        {
            var game    = CreateGame(new[] { Player(20), Player(18) });
            var results = RecordMatchResults(game);
            game.StartChipReady();
            var match = game.PlayMatchAsync(disposeGame.Token);
            input.Stand();
            input.Stand();

            var outcome = match.GetAwaiter().GetResult();

            Assert.AreSame(results.Single(), outcome.MatchResult);
            Assert.IsFalse(outcome.IsGameOver);
        }

        // 参加のチップ 5 枚を払うと 0 枚になる人が負ける
        [Test]
        public void PlayMatch_ChipRunsOut_ReturnsGameOver()
        {
            var game = CreateGame(new[] { Player(20), new FakePlayer(18, chip: 5) });
            game.StartChipReady();
            var match = game.PlayMatchAsync(disposeGame.Token);
            input.Stand();
            input.Stand();

            Assert.IsTrue(match.GetAwaiter().GetResult().IsGameOver);
        }

        [Test]
        public void Win_WinnerTakesAllBets()
        {
            var players = new[] { Player(20), Player(18) };

            PlayMatchAllStand(players);

            AssertChips(players, 105, 95);
        }

        [Test]
        public void Draw_SplitsBetsAmongDrawers()
        {
            var players = new[] { Player(20), Player(20) };

            PlayMatchAllStand(players);

            AssertChips(players, 100, 100);
        }

        [Test]
        public void DrawWithBust_BetsGoToDrawers()
        {
            var players = new[] { Player(20), Player(20), Player(18), Player(25) };

            PlayMatchAllStand(players);

            AssertChips(players, 105, 105, 95, 95);
        }

        // 賭け金 15 枚を 2 人で分けると 1 枚余る。余りは前の席の人に渡し、チップの合計を変えない
        [Test]
        public void Draw_UnevenPot_GivesRemainderToFrontSeat()
        {
            var players = new[] { Player(20), Player(20), Player(18) };

            PlayMatchAllStand(players);

            AssertChips(players, 103, 102, 95);
        }

        // カードの効果で途中から加わったプレイヤーも、番が回り、勝てば賭け金を受け取る
        [Test]
        public void AddedPlayer_IsJudged()
        {
            var first   = Player(18);
            var second  = Player(10);
            var added   = Player(20);
            var game    = CreateGame(new[] { first, second });
            var results = RecordMatchResults(game);
            game.StartChipReady();
            game.PlayMatchAsync(disposeGame.Token).Forget();
            game.AddPlayer(added);

            input.Stand();
            input.Stand();
            input.Stand();

            Assert.AreEqual(1, added.StartTurnCount);
            Assert.AreEqual(2, results.Single().Winners.Single().Index);
            AssertChips(new[] { first, second, added }, 95, 95, 110);
        }

        [Test]
        public void DealtAddAutoPlayerCard_AddsAutoPlayer()
        {
            var joker = new AddAutoPlayerCard(
                new CardScore(0), null, null, new List<ICard>(), "Auto", new Chip(10), new CardScore(17), new FakeRandomSource());
            var game  = CreateGame(new[] { Player(10), Player(10) }, joker);
            game.PlayMatchAsync(disposeGame.Token).Forget();

            input.Hit();

            Assert.AreEqual(3, game.Players.Count);
            Assert.IsInstanceOf<DealerPlayer>(game.Players[2]);
        }

        // スタンドしないディーラーでも、バーストした時点で勝負が終わり、それ以上は引かない
        [Test]
        public void InfiniteActionDealer_HitsUntilBust()
        {
            var first   = Player(18);
            var dealer  = new DealerPlayer(new List<ICard>(), "Dealer", null, new Chip(100), PlayerStyle.InfiniteActionDealer(), new FakeRandomSource());
            var game    = CreateGame(new IGamePlayable[] { first, dealer }, new FakeCard(10), new FakeCard(10), new FakeCard(10));
            var results = RecordMatchResults(game);
            game.PlayMatchAsync(disposeGame.Token).Forget();

            input.Stand();

            Assert.AreEqual(3, dealer.Cards.Value.Count);
            Assert.AreEqual(0, results.Single().Winners.Single().Index);
            CollectionAssert.AreEqual(new[] { 1 }, results.Single().Losers.Select(r => r.Index).ToArray());
        }
    }
}
