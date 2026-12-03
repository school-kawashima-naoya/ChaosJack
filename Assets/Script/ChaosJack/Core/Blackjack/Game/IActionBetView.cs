using ChaosJack.Core.Blackjack.Chips;
using R3;

namespace ChaosJack.Core.Blackjack.Game
{
    public interface IActionBetView
    {
        public Observable<Chip> OnBet { get; }

        public void SetMaxBet(Chip maxBet);
    }
}
