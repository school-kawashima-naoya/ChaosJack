using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Game;
using R3;

namespace ChaosJack.Core.Blackjack.Card
{
    public interface ICard
    {
        public IArt FrontArt { get; }
        public IArt BackArt  { get; }
        public ReadOnlyReactiveProperty<bool> IsFaceDown { get; }

        public void TurnOver();
        public CompositeCardScore CompositeScore(CompositeCardScore score);
        public void OnReceived(IGamePlayerManageable game);
        public ICard Copy();
    }
}
