using ChaosJack.Core.Blackjack.CardDeck;
using ChaosJack.Unity.Art;
using System.Linq;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.CardDeck
{
    [CreateAssetMenu(fileName = "NormalCardDeck", menuName = "Game/Data/Blackjack/CardDeck/NormalCardDeck", order = 0)]
    public sealed class NormalCardDeckData : CardDeckDataBase
    {
        [SerializeField] private Sprite sprite;


        public override ICardDeck Copy()
        {
            return new NormalCardDeck(
                InitCards.Select(card => card.Copy()).ToList(),
                new SpriteArt(sprite));
        }
    }
}
