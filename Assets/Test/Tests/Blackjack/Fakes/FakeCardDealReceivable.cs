using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.CardDealer;
using System.Collections.Generic;

namespace ChaosJack.Core.Blackjack.Tests.Fakes
{
    /// <summary>
    /// NormalCardDealer のテスト用の受け取り手。受け取ったカードを記録する。
    /// </summary>
    public sealed class FakeCardDealReceivable : ICardDealReceivable
    {
        public List<ICard> ReceivedCards { get; } = new();
        public bool IsTurnOverDealCard   { get; set; }

        public void ReceiveCard(ICard card) => ReceivedCards.Add(card);
    }
}
