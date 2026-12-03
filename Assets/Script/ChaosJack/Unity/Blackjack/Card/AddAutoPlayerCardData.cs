using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.CardDealer;
using ChaosJack.Unity.Blackjack.Chips;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.Card
{
    [CreateAssetMenu(fileName = "AddAutoPlayerCard", menuName = "Game/Data/Blackjack/Card/AddAutoPlayerCard", order = 0)]
    public sealed class AddAutoPlayerCardData : CardDataBase
    {
        [SerializeField] private List<CardDataBase> initPlayerCards;
        [SerializeField] private string autoPlayerName;
        [SerializeField] private ChipData autoPlayerChip;
        [SerializeField] private CardScoreData autoPlayerStandScore;

        public override ICard Copy()
        {
            return new AddAutoPlayerCard(
                CardScore,
                FrontArt,
                BackArt,
                initPlayerCards.Select(card => card.Copy()).ToList(),
                autoPlayerName,
                autoPlayerChip,
                autoPlayerStandScore,
                SystemRandomSource.Shared);
        }
    }
}
