using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.CardDeck;

namespace ChaosJack.Core.Blackjack.CardDealer
{
    public sealed class NormalCardDealer : ICardDealer
    {
        private readonly IRandomSource random;

        private readonly IArt art;
        public IArt Art => art;

        public NormalCardDealer(IArt art, IRandomSource random)
        {
            this.art    = art;
            this.random = random;
        }

        public ICard DrawCardFor(ICardDealReceivable receiver, ICardDeck deck)
        {
            var card = deck.DrawCard(random.Next(deck.Cards.Count));
            if (receiver.IsTurnOverDealCard)
            {
                card.TurnOver();
            }
            return card;
        }
    }
}
