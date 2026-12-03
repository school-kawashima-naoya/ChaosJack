using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.CardDealer;
using ChaosJack.Core.Blackjack.CardDeck;
using ChaosJack.Core.Blackjack.Chips;
using ChaosJack.Core.Blackjack.Game.GameJudge;
using ChaosJack.Core.Blackjack.Player;
using Cysharp.Threading.Tasks;
using ObservableCollections;
using R3;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace ChaosJack.Core.Blackjack.Game
{
    public sealed class NormalGame : IGame
    {
        private const int INITIAL_CARDS_PER_PLAYER = 2;

        private readonly ReactiveProperty<Chip> maxBetChip = new(new Chip(0));
        private readonly ReactiveProperty<Chip> betChip    = new(new Chip(0));
        private readonly GameRule rule;
        private readonly IReadOnlyList<IGamePlayable> initPlayers;
        private readonly ObservableList<IGamePlayable> players = new();
        private readonly ICardDealer cardDealer;
        private readonly ICardDeck   cardDeck  ;
        private readonly IGameJudge  judge;
        private readonly IPlayerActionInput  actionInput;
        private readonly ICardDealPerformance dealPerformance;
        private readonly CancellationToken disposeGame;

        private readonly Subject<IGamePlayable> onTurnStarted    = new();
        private readonly Subject<IGamePlayable> onBust           = new();
        private readonly Subject<GameResult>    onMatchCompleted = new();

        public IReadOnlyList<IGamePlayable>           InitPlayers      => initPlayers;
        public IReadOnlyObservableList<IGamePlayable> Players          => players;
        public ReadOnlyReactiveProperty<Chip>         BetChip          => betChip;
        public Observable<IGamePlayable>              OnTurnStarted    => onTurnStarted;
        public Observable<IGamePlayable>              OnBust           => onBust;
        public Observable<GameResult>                 OnMatchCompleted => onMatchCompleted;


        public NormalGame(
            IReadOnlyList<IGamePlayable> players,
            GameRule    rule,
            ICardDealer cardDealer,
            ICardDeck   cardDeck,
            IGameJudge  judge,
            IPlayerActionInput   actionInput,
            ICardDealPerformance dealPerformance,
            CancellationToken disposeGame)
        {
            this.rule            = rule;
            this.disposeGame     = disposeGame;
            this.cardDealer      = cardDealer;
            this.cardDeck        = cardDeck;
            this.judge           = judge;
            this.actionInput     = actionInput;
            this.dealPerformance = dealPerformance;
            initPlayers = players;
            foreach (var player in players)
            {
                AddPlayer(player);
            }
        }


        public void StartChipReady()
        {
            var chipReady = new ChipReadyService(players);
            chipReady.Execute(rule.EntryChip);
        }

        public async UniTask DealInitialCardsAsync(CancellationToken token)
        {
            for (var round = 0; round < INITIAL_CARDS_PER_PLAYER; round++)
            {
                for (var i = 0; i < players.Count; i++)
                {
                    await DealCardAsync(i, token);
                }
            }
        }

        public async UniTask<MatchOutcome> PlayMatchAsync(CancellationToken token)
        {
            for (var i = 0; i < players.Count; i++)
            {
                var player = players[i];
                player.StartTurn(i == 0 ? new Chip(0) : maxBetChip.Value);
                onTurnStarted.OnNext(player);
                await PlayTurnAsync(i, token);

                // 誰かがバーストしたら、残りの人の番を待たずに勝負を終える
                if (BlackjackRule.IsBust(player.Score))
                {
                    onBust.OnNext(player);
                    break;
                }
            }

            return CompleteMatch();
        }

        private async UniTask PlayTurnAsync(int index, CancellationToken token)
        {
            var player = players[index];
            while (!BlackjackRule.IsBust(player.Score))
            {
                switch (await player.DecideActionAsync(actionInput, token))
                {
                    case PlayerAction.Stand:
                        return;
                    case PlayerAction.Bet bet:
                        player.BetAction(bet.Chip);
                        break;
                    case PlayerAction.Hit:
                        await DealCardAsync(index, token);
                        break;
                }
            }
        }

        private async UniTask DealCardAsync(int index, CancellationToken token)
        {
            var card = cardDealer.DrawCardFor(players[index], cardDeck);
            await dealPerformance.PlayAsync(index, card, token);
            players[index].ReceiveCard(card);
            card.OnReceived(this);
        }

        private MatchOutcome CompleteMatch()
        {
            // 途中から加わったプレイヤーも賭けているので勝負には入れる。ゲーム終了の判定は最初からいたプレイヤーだけ
            var matchResult = judge.MatchJudge(players);
            foreach(var winner in matchResult.Winners)
            {
                winner.Player.WinMatch(betChip.Value);
            }

            if (matchResult.IsDraw())
            {
                ShareBetChipAmongDrawers(matchResult.Drawers);
            }

            onMatchCompleted.OnNext(matchResult);

            // 引き分けでも、負けた人のチップが 0 になっていればゲームを終える
            var isGameOver = judge.TryGameJudge(initPlayers, out _);
            return new MatchOutcome(matchResult, isGameOver);
        }

        // 賭け金の合計を引き分けた人数で等分する。
        // 割り切れない分は前の席の人から 1 枚ずつ足し、チップの合計が変わらないようにする
        private void ShareBetChipAmongDrawers(IReadOnlyList<PlayerResult> drawers)
        {
            var total     = betChip.Value.AsPrimitive();
            var share     = total / drawers.Count;
            var remainder = total % drawers.Count;
            for (int i = 0; i < drawers.Count; i++)
            {
                var extra = i < remainder ? 1 : 0;
                drawers[i].Player.DrawMatch(new Chip(share + extra));
            }
        }

        public void AddPlayer(IGamePlayable player)
        {
            players.Add(player);
            player.OnBet.Subscribe(betChip =>
            {
                if(maxBetChip.Value < betChip)
                {
                    maxBetChip.Value = betChip;
                }
                this.betChip.Value += betChip;
            }).RegisterTo(disposeGame);
        }
    }
}
