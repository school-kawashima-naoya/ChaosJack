using ChaosJack.Core.Blackjack.Chips;
using System;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.Chips
{
    [Serializable]
    public struct ChipData
    {
        [SerializeField] private int amount;

        public ChipData(int amount)
        {
            this.amount = amount;
        }

        public static implicit operator Chip(ChipData serializable)
            => new(serializable.amount);
    }
}