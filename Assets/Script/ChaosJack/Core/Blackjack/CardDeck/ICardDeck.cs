using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Card;
using System.Collections.Generic;

namespace ChaosJack.Core.Blackjack.CardDeck
{
    public interface ICardDeck
    {
        public IReadOnlyCollection<ICard> Cards { get; }
        public IArt Art { get; }

        public ICard DrawCard(int cardIndex);
        public ICardDeck ResetClone();
    }
}
