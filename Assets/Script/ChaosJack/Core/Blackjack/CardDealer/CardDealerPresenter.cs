using ChaosJack.Core.Blackjack.Card;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace ChaosJack.Core.Blackjack.CardDealer
{
    public sealed class CardDealerPresenter : ICardDealPerformance
    {
        private readonly ICardDealerView view;

        public CardDealerPresenter(ICardDealerView view)
        {
            this.view = view;
        }

        public UniTask PlayAsync(int playerIndex, ICard card, CancellationToken token)
        {
            return view.DealCardAsync(playerIndex, card.VisibleArt(), token);
        }
    }
}
