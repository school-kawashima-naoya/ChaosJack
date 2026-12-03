namespace ChaosJack.Core.Blackjack.Game
{
    public static class GameResultExtensions
    {
        // バーストした人や点数の低い人が負けていても、勝った人がいなければ引き分け
        public static bool IsDraw(this GameResult result)
        {
            return result.Winners.Count == 0 && result.Drawers.Count > 0;
        }
    }
}