using ChaosJack.Core.Blackjack.Chips;

namespace ChaosJack.Core.Blackjack.Game
{
    public sealed class GameRule
    {
        public Chip EntryChip { get; }

        public GameRule(Chip entryChip)
        {
            EntryChip = entryChip;
        }
    }
}
