using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.CardDealer;
using ChaosJack.Core.Blackjack.Chips;
using ChaosJack.Core.Blackjack.Game;
using ChaosJack.Core.Blackjack.Player;
using R3;
using System.Collections.Generic;

namespace ChaosJack.Core.Blackjack.Card
{
    public sealed class AddAutoPlayerCard : ICard
    {
        private readonly CardScore score;

        public IArt FrontArt { get; }
        public IArt BackArt  { get; }
        // 裏返らないカードなので、ずっと表のまま
        public ReadOnlyReactiveProperty<bool> IsFaceDown { get; } = new ReactiveProperty<bool>(false);
        private readonly IReadOnlyList<ICard> initPlayerCards;
        private readonly string    autoPlayerName;
        private readonly Chip      autoPlayerChip;
        private readonly CardScore autoPlayerStandScore;
        private readonly IRandomSource random;



        public AddAutoPlayerCard(
            CardScore score,
            IArt frontArt,
            IArt backArt,
            IReadOnlyList<ICard> cards,
            string autoPlayerName,
            Chip autoPlayerChip,
            CardScore autoPlayerStandScore,
            IRandomSource random)
        {
            this.random      = random;
            this.score       = score;
            FrontArt         = frontArt;
            BackArt          = backArt;
            this.initPlayerCards      = cards;
            this.autoPlayerName       = autoPlayerName;
            this.autoPlayerChip       = autoPlayerChip;
            this.autoPlayerStandScore = autoPlayerStandScore;
        }

        public CompositeCardScore CompositeScore(CompositeCardScore score)
        {
            score.AddBasicScore(new(this.score, false));
            return score;
        }

        public void OnReceived(IGamePlayerManageable game)
        {
            game.AddPlayer(new DealerPlayer(initPlayerCards, autoPlayerName, FrontArt, autoPlayerChip, PlayerStyle.AutoDealer(autoPlayerStandScore), random));
        }

        public void TurnOver()
        {

        }

        public ICard Copy()
        {
            return new AddAutoPlayerCard(
                score,
                FrontArt,
                BackArt,
                initPlayerCards,
                autoPlayerName,
                autoPlayerChip,
                autoPlayerStandScore,
                random);
        }
    }
}
