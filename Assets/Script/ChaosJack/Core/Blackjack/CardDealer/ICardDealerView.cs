using ChaosJack.Core.Art;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace ChaosJack.Core.Blackjack.CardDealer
{
    public interface ICardDealerView
    {
        /// <summary>
        /// 山札から playerIndex の人の手元まで、cardArt のカードを持った手を動かす
        /// </summary>
        public UniTask DealCardAsync(int playerIndex, IArt cardArt, CancellationToken token);
    }
}
