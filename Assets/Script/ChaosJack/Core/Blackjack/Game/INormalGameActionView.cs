using R3;

namespace ChaosJack.Core.Blackjack.Game
{
    public interface INormalGameActionView
    {
        public Observable<Unit> OnStand { get; }
        public Observable<Unit> OnHit   { get; }
        public IActionBetView BetActionView { get; }

        public void Show();
        public void Hide();
    }
}
