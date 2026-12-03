using ChaosJack.Core.Blackjack.Player;
using ChaosJack.Unity.Blackjack.Chips;
using System.Linq;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.Player
{
    [CreateAssetMenu(fileName = "NormalPlayer", menuName = "Game/Data/Blackjack/Player/NormalPlayer", order = 0)]
    public sealed class NormalPlayerData : PlayerDataBase
    {
        [SerializeField] private ChipData chip;

        public override IGamePlayable CopyPlayer()
        {
            return new GamePlayer(InitCards.Select(card => card.Copy()).ToList(), DisplayName, Art, chip, PlayerStyle.Human());
        }
    }
}
