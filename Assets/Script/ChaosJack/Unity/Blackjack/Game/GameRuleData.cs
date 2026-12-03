using ChaosJack.Core.Blackjack.Game;
using ChaosJack.Unity.Blackjack.Chips;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.Game
{
    [CreateAssetMenu(fileName = "GameRule", menuName = "Game/Data/Blackjack/GameRule", order = 0)]
    public sealed class GameRuleData : ScriptableObject
    {
        [SerializeField] private ChipData entryChip;

        public GameRule Copy() => new(entryChip);
    }
}
