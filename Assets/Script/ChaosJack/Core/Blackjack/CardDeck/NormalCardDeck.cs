using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Card;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ChaosJack.Core.Blackjack.CardDeck
{
    public sealed class NormalCardDeck : ICardDeck
    {
        private readonly List<ICard> cards;
        private readonly IReadOnlyCollection<ICard> initCards;

        public IReadOnlyCollection<ICard> Cards => cards;

        private readonly IArt art;
        public IArt Art => art;


        public NormalCardDeck(IReadOnlyCollection<ICard> initCards, IArt art)
        {
            this.initCards = initCards;
            cards  = initCards.Select(card => card.Copy()).ToList();
            this.art = art;
        }

        public ICard DrawCard(int drawCardIndex)
        {
            if (cards.Count == 0)
                throw new InvalidOperationException("山札が空です。");

            var card = cards[drawCardIndex];
            cards.RemoveAt(drawCardIndex);
            return card;
        }

        public ICardDeck ResetClone()
        {
            return new NormalCardDeck(initCards.Select(card => card.Copy()).ToList(), art);
        }
    }
}
