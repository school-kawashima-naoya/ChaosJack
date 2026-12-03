using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Game;
using R3;
using System.Collections.Generic;

namespace ChaosJack.Core.Blackjack.Card
{
    public sealed class AdditionScoreCard : ICard
    {
        private readonly CardScore cardScore    ;
        private readonly IReadOnlyCollection<CardScore> additionScores;
        private readonly ReactiveProperty<bool> isFaceDown = new(false);

        public IArt FrontArt { get; }
        public IArt BackArt  { get; }
        public ReadOnlyReactiveProperty<bool> IsFaceDown => isFaceDown;


        public AdditionScoreCard(
            CardScore cardScore,
            IReadOnlyCollection<CardScore> additionScore,
            IArt      frontArt,
            IArt      backArt)
        {
            this.cardScore      = cardScore;
            this.additionScores = additionScore;
            FrontArt            = frontArt;
            BackArt             = backArt;
        }

        public void TurnOver()
        {
            isFaceDown.Value = !isFaceDown.Value;
        }
        public CompositeCardScore CompositeScore(CompositeCardScore score)
        {
            score.AddBasicScore(new CompositeCardScore.ScoreItem(cardScore    , isFaceDown.Value));
            foreach (var additionScore in additionScores)
            {
                score.AddAdditionScore(new CompositeCardScore.ScoreItem(additionScore, isFaceDown.Value));
            }
            return score;
        }

        public void OnReceived(IGamePlayerManageable game)
        {

        }

        public ICard Copy()
        {
            return new AdditionScoreCard(cardScore, additionScores, FrontArt, BackArt);
        }
    }
}
