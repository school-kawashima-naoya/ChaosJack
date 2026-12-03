using ChaosJack.Core.Blackjack.CardDeck;
using ChaosJack.Unity.Blackjack.Card;
using System.Collections.Generic;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.CardDeck
{
    public abstract class CardDeckDataBase : ScriptableObject
    {
        [SerializeField] private List<CardDataBase> initCards ;

        protected IReadOnlyCollection<CardDataBase> InitCards { get => initCards; }

        public abstract ICardDeck Copy();
    }
}
