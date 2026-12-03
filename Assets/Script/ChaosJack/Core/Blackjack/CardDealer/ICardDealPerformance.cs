using ChaosJack.Core.Blackjack.Card;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace ChaosJack.Core.Blackjack.CardDealer
{
    /// <summary>
    /// カードを配る演出。終わるまで待てる
    /// </summary>
    public interface ICardDealPerformance
    {
        public UniTask PlayAsync(int playerIndex, ICard card, CancellationToken token);
    }
}
