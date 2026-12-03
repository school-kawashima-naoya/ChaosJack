using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.Chips;
using Cysharp.Threading.Tasks;
using R3;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace ChaosJack.Core.Blackjack.Player
{
    public class GamePlayer : IGamePlayable
    {
        private readonly IReadOnlyList<ICard>   initCards;
        private readonly Chip                   initChip;
        private readonly PlayerStyle            style;
        private readonly ReactiveProperty<Chip> chip;
        private readonly Subject<Unit>          onStartTurn = new();
        private readonly Subject<Chip>          onBet       = new();

        public string    Name      { get; }
        public IArt      PlayerArt { get; }
        public CardGroup Cards     { get; private set; }

        public CompositeCardScore             Score       => Cards.TotalScore;
        public ReadOnlyReactiveProperty<Chip> Chip        => chip;
        public Observable<Unit>               OnStartTurn => onStartTurn;
        public Observable<Chip>               OnBet       => onBet;

        public bool IsTurnOverDealCard => style.FaceDownDeal switch
        {
            FaceDownDeal.AllBeforeTurn        => !Cards.IsRevealed,
            FaceDownDeal.SecondCardBeforeTurn => !Cards.IsRevealed && Cards.Value.Count == 1,
            _                                 => false,
        };


        public GamePlayer(
            IReadOnlyList<ICard> initCards,
            string      name,
            IArt        art,
            Chip        chip,
            PlayerStyle style)
        {
            Name           = name;
            PlayerArt      = art;
            this.initCards = initCards;
            this.style     = style;
            initChip       = chip;
            this.chip      = new(chip);
            Cards          = NewHand();
        }

        public void StartMatch()
        {
            Cards = NewHand();
            if (style.ResetsChipEachMatch)
            {
                chip.Value = initChip;
            }
        }

        private CardGroup NewHand()
        {
            return new CardGroup(initCards.Select(card => card.Copy()).ToList(), style.InitScore);
        }

        public void ReceiveCard(ICard card)
        {
            Cards.ReceiveCard(card, IsTurnOverDealCard);
        }

        public UniTask<PlayerAction> DecideActionAsync(IPlayerActionInput input, CancellationToken token)
            => style.Decider.DecideAsync(this, input, token);

        public void StartTurn(Chip requireChip)
        {
            Cards.Reveal();
            onStartTurn.OnNext(Unit.Default);
            BetAction(requireChip * style.BetMultiplier);
        }

        // 持っている額までしか払えないので、実際に払った額を知らせる
        public void BetAction(Chip betChip)
        {
            var before = chip.Value;
            chip.Value = (before - betChip).ClampMin(new Chip(0));
            onBet.OnNext(before - chip.Value);
        }

        public void WinMatch (Chip receiveChip) => chip.Value += receiveChip;
        public void DrawMatch(Chip receiveChip) => chip.Value += receiveChip;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public void DEBUG_SET_CHIP(Chip chip)
        {
            this.chip.Value = chip;
        }
#endif
    }
}
