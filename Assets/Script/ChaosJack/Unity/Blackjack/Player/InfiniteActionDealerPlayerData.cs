using ChaosJack.Core.Blackjack.CardDealer;
using ChaosJack.Core.Blackjack.Player;
using ChaosJack.Unity.Blackjack.Chips;
using System.Linq;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.Player
{
    [CreateAssetMenu(fileName = "InfiniteActionDealerPlayer", menuName = "Game/Data/Blackjack/Player/InfiniteActionDealerPlayer", order = 0)]
    public sealed class InfiniteActionDealerPlayerData : DealerPlayerDataBase
    {
        [SerializeField] private ChipData chip;


        public override IGamePlayableDealer CopyDealer()
            => new DealerPlayer(InitCards.Select(card => card.Copy()).ToList(), DisplayName, Art, chip, PlayerStyle.InfiniteActionDealer(), SystemRandomSource.Shared);
    }
}
