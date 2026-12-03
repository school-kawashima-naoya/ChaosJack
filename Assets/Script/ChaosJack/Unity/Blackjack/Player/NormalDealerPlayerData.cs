using ChaosJack.Core.Blackjack.CardDealer;
using ChaosJack.Core.Blackjack.Player;
using ChaosJack.Unity.Blackjack.Card;
using ChaosJack.Unity.Blackjack.Chips;
using System.Linq;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.Player
{
    [CreateAssetMenu(fileName = "NormalDealerPlayer", menuName = "Game/Data/Blackjack/Player/NormalDealerPlayer", order = 0)]
    public sealed class NormalDealerPlayerData : DealerPlayerDataBase
    {
        [SerializeField] private ChipData chip;
        [SerializeField] private CardScoreData standScore;

        public override IGamePlayableDealer CopyDealer()
            => new DealerPlayer(InitCards.Select(card => card.Copy()).ToList(), DisplayName, Art, chip, PlayerStyle.NormalDealer(standScore), SystemRandomSource.Shared);
    }
}