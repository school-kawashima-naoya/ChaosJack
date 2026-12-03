using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.CardDealer;
using ChaosJack.Core.Blackjack.CardDeck;
using ChaosJack.Core.Blackjack.Chips;
using System.Collections.Generic;

namespace ChaosJack.Core.Blackjack.Player
{
    /// <summary>
    /// 自分も勝負に加わりながら、山札からカードを配るプレイヤー
    /// </summary>
    public sealed class DealerPlayer : GamePlayer, IGamePlayableDealer
    {
        private readonly NormalCardDealer cardDealer;

        public IArt Art => PlayerArt;


        public DealerPlayer(
            IReadOnlyList<ICard> initCards,
            string        name,
            IArt          art,
            Chip          chip,
            PlayerStyle   style,
            IRandomSource random)
            : base(initCards, name, art, chip, style)
        {
            cardDealer = new(art, random);
        }

        public ICard DrawCardFor(ICardDealReceivable receiver, ICardDeck deck) => cardDealer.DrawCardFor(receiver, deck);
    }
}
