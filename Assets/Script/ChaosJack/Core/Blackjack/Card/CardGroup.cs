using ObservableCollections;
using System.Collections.Generic;

namespace ChaosJack.Core.Blackjack.Card
{
    public sealed class CardGroup
    {
        private readonly CardScore initScore;
        private readonly ObservableList<ICard> cards = new();
        private readonly List<ICard> faceDownCards = new();
        public IReadOnlyObservableList<ICard> Value => cards;
        public bool IsRevealed { get; private set; }
        public CompositeCardScore TotalScore
        {
            get
            {
                var compositeScore = new CompositeCardScore();
                compositeScore.AddBasicScore(new(initScore, true));
                foreach (var card in cards)
                {
                    card.CompositeScore(compositeScore);
                }
                return compositeScore;
            }
        }   

        public CardGroup(
            IReadOnlyCollection<ICard> initCards,
            CardScore initScore)
        {
            foreach (var card in initCards)
            {
                cards.Add(card);
            }
            this.initScore = initScore;
        }

        public void ReceiveCard(ICard card, bool isFaceDown)
        {
            if (isFaceDown)
                faceDownCards.Add(card);

            cards.Add(card);
        }

        public void Reveal()
        {
            IsRevealed = true;
            foreach (var card in faceDownCards)
            {
                card.TurnOver();
            }
            faceDownCards.Clear();
        }
    }
}
