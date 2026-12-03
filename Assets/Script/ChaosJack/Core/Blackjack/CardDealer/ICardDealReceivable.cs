using ChaosJack.Core.Blackjack.Card;

namespace ChaosJack.Core.Blackjack.CardDealer
{
    public interface ICardDealReceivable
    {
        public void ReceiveCard(ICard card);
        public bool IsTurnOverDealCard { get; }
    }
}
