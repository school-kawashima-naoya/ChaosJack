using ChaosJack.Core.Art;

namespace ChaosJack.Core.Blackjack.Card
{
    public static class CardExtensions
    {
        /// <summary>今見えている面の絵</summary>
        public static IArt VisibleArt(this ICard card)
            => card.IsFaceDown.CurrentValue ? card.BackArt : card.FrontArt;
    }
}
