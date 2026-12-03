using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Unity.Art;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.Card
{
    public abstract class CardDataBase : ScriptableObject
    {
        [SerializeField] private CardScoreData cardScore;
        [SerializeField] private Sprite         frontSprite;
        [SerializeField] private Sprite         backSprite ;


        protected CardScore CardScore   => cardScore;
        protected IArt      FrontArt    => new SpriteArt(frontSprite);
        protected IArt      BackArt     => new SpriteArt(backSprite);
        public abstract ICard Copy();
    }
}
