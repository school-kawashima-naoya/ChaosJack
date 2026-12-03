using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Game;
using R3;

namespace ChaosJack.Core.Blackjack.Card
{
    public sealed class NormalCard : ICard
    {
        private readonly CardScore score;
        private readonly ReactiveProperty<bool> isFaceDown = new(false);

        public IArt FrontArt { get; }
        public IArt BackArt  { get; }
        public ReadOnlyReactiveProperty<bool> IsFaceDown => isFaceDown;


        public NormalCard(
            CardScore score,
            IArt frontArt,
            IArt backArt)
        {
            this.score = score;
            FrontArt   = frontArt;
            BackArt    = backArt;
        }

        public void TurnOver()
        {
            isFaceDown.Value = !isFaceDown.Value;
        }
        public CompositeCardScore CompositeScore(CompositeCardScore composite)
        {
            composite.AddBasicScore(new(score, isFaceDown.Value));
            return composite;
        }

        public void OnReceived(IGamePlayerManageable game)
        {
        }

        public ICard Copy()
        {
            return new NormalCard(
                score,
                FrontArt,
                BackArt);
        }
    }
}
