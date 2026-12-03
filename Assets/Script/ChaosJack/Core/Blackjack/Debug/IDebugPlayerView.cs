using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Chips;
using R3;

namespace ChaosJack.Core.Blackjack.Debug
{
    public interface IDebugPlayerView
    {
        public Observable<Unit> OnClickAddChip      { get; }
        public Observable<Unit> OnClickDecreaseChip { get; }

        public void Show(string playerName, IArt playerArt, Chip chip);
        public void ShowChip(Chip chip);
    }
}
