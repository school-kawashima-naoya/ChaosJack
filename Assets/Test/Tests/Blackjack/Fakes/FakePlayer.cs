using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.Chips;
using ChaosJack.Core.Blackjack.Player;
using Cysharp.Threading.Tasks;
using R3;
using System;
using System.Collections.Generic;
using System.Threading;

namespace ChaosJack.Core.Blackjack.Tests.Fakes
{
    /// <summary>
    /// 点数とチップを決めて作れるテスト用のプレイヤー。
    /// ターンが来ても自分からは賭けないので、賭け金はテストで決めた額だけになる。
    /// </summary>
    public sealed class FakePlayer : IGamePlayable
    {
        private readonly ReactiveProperty<Chip> chip;
        private readonly Func<PlayerAction> autoAction;
        private readonly Subject<Unit> onStartTurn = new();
        private readonly Subject<Chip> onBet = new();

        public CardGroup Cards { get; }
        public IArt PlayerArt { get; } = new FakeArt("player");
        public CompositeCardScore Score => Cards.TotalScore;
        public ReadOnlyReactiveProperty<Chip> Chip => chip;
        public Observable<Unit> OnStartTurn => onStartTurn;
        public Observable<Chip> OnBet => onBet;
        public bool IsTurnOverDealCard => false;
        public string Name => "Fake Player";

        /// <summary>StartTurn が呼ばれた回数</summary>
        public int StartTurnCount { get; private set; }
        /// <summary>最後の StartTurn で求められた賭け金</summary>
        public Chip LastRequireChip { get; private set; }

        /// <param name="score">手札の代わりに最初から持つ点数</param>
        /// <param name="autoAction">渡すと自動で動くプレイヤーになり、行動を決めるたびに呼ばれる</param>
        public FakePlayer(int score, int chip = 0, Func<PlayerAction> autoAction = null)
            : this(new List<ICard>(), new CardScore(score), chip, autoAction)
        {
        }

        public FakePlayer(IReadOnlyCollection<ICard> cards, int chip = 0)
            : this(cards, new CardScore(0), chip, null)
        {
        }

        private FakePlayer(IReadOnlyCollection<ICard> cards, CardScore initScore, int chip, Func<PlayerAction> autoAction)
        {
            Cards           = new CardGroup(cards, initScore);
            this.chip       = new ReactiveProperty<Chip>(new Chip(chip));
            this.autoAction = autoAction;
        }

        public UniTask<PlayerAction> DecideActionAsync(IPlayerActionInput input, CancellationToken token)
        {
            return autoAction != null
                ? UniTask.FromResult(autoAction())
                : input.WaitActionAsync(this, token);
        }

        public void StartTurn(Chip requireChip)
        {
            StartTurnCount++;
            LastRequireChip = requireChip;
            onStartTurn.OnNext(Unit.Default);
        }

        public void ReceiveCard(ICard card) => Cards.ReceiveCard(card, IsTurnOverDealCard);

        public void StartMatch()
        {
        }

        public void BetAction(Chip chip)
        {
            this.chip.Value -= chip;
            onBet.OnNext(chip);
        }

        public void WinMatch(Chip receiveChip) => chip.Value += receiveChip;
        public void DrawMatch(Chip receiveChip) => chip.Value += receiveChip;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public void DEBUG_SET_CHIP(Chip chip)
        {
            this.chip.Value = chip;
        }
#endif
    }
}
