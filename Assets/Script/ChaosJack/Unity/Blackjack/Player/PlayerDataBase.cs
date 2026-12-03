using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Player;
using ChaosJack.Unity.Art;
using ChaosJack.Unity.Blackjack.Card;
using System.Collections.Generic;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.Player
{
    public abstract class PlayerDataBase : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private Sprite sprite;
        [SerializeField] private List<CardDataBase> initCards;

        protected string DisplayName => displayName;
        protected IArt   Art         => new SpriteArt(sprite);
        protected IReadOnlyList<CardDataBase> InitCards => initCards;

        public abstract IGamePlayable CopyPlayer();
    }
}
