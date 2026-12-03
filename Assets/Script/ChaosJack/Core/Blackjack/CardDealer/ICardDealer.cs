using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.CardDeck;

namespace ChaosJack.Core.Blackjack.CardDealer
{
    public interface ICardDealer
    {
        public IArt Art { get; }

        public ICard DrawCardFor(ICardDealReceivable receiver, ICardDeck deck);
    }
}
