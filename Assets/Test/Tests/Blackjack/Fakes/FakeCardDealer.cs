using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.CardDealer;
using ChaosJack.Core.Blackjack.CardDeck;
using System.Collections.Generic;

namespace ChaosJack.Core.Blackjack.Tests.Fakes
{
    /// <summary>
    /// NormalGame のテスト用の配り手。山札を使わず、決めておいたカードを順に配る
    /// </summary>
    public sealed class FakeCardDealer : ICardDealer
    {
        private readonly Queue<ICard> cards;

        public FakeCardDealer(params ICard[] cards)
        {
            this.cards = new Queue<ICard>(cards);
        }

        public IArt Art { get; } = new FakeArt("dealer");

        public ICard DrawCardFor(ICardDealReceivable receiver, ICardDeck deck) => cards.Dequeue();
    }
}
