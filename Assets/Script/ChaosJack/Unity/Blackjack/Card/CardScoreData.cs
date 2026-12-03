using ChaosJack.Core.Blackjack.Card;
using System;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.Card
{
    [Serializable]
    public struct CardScoreData
    {
        [SerializeField] private int value;

        public CardScoreData(int value)
        {
            this.value = value;
        }

        public static implicit operator CardScore(CardScoreData serializable) => new(serializable.value);
    }
}