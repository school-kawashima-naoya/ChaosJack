using ChaosJack.Core.Blackjack.Chips;

namespace ChaosJack.Core.Blackjack.Player
{
    public abstract record PlayerAction
    {
        private PlayerAction() { }

        public sealed record Hit   : PlayerAction;
        public sealed record Stand : PlayerAction;
        public sealed record Bet(Chip Chip) : PlayerAction;
    }
}
