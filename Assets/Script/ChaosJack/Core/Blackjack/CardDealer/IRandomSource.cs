namespace ChaosJack.Core.Blackjack.CardDealer
{
    public interface IRandomSource
    {
        /// <summary>0 以上 maxExclusive 未満の整数を返す</summary>
        int Next(int maxExclusive);
    }
}
