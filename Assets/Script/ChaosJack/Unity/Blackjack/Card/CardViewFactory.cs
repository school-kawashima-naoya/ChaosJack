using Alchemy.Inspector;
using System;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.Card
{
    [Serializable]
    public sealed class CardViewFactory
    {
        [SerializeField] private Transform _parent;
        [SerializeField, AssetsOnly] private CardView _cardViewPrefab;

        public CardView Create() => UnityEngine.Object.Instantiate(_cardViewPrefab, _parent, true);
    }
}
