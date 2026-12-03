using ChaosJack.Core.Blackjack.CardDealer;
using ChaosJack.Core.Blackjack.Player;
using ChaosJack.Unity.Blackjack.Card;
using ChaosJack.Unity.Blackjack.Chips;
using System.Linq;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.Player
{
    [CreateAssetMenu(fileName = "InitMinusDealerPlayer", menuName = "Game/Data/Blackjack/Player/InitMinusDealerPlayer", order = 0)]
    public sealed class InitMinusDealerPlayerData : DealerPlayerDataBase
    {
        [SerializeField] private CardScoreData initMinusScore;
        [SerializeField] private ChipData chip;
        [SerializeField] private CardScoreData standScore;
        [SerializeField] private int betMultiplier;


        public override IGamePlayableDealer CopyDealer()
            => new DealerPlayer(InitCards.Select(card => card.Copy()).ToList(), DisplayName, Art, chip, PlayerStyle.InitMinusDealer(initMinusScore, standScore, betMultiplier), SystemRandomSource.Shared);
    }
}
