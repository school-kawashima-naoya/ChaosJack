using ChaosJack.Core.Blackjack.Card;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.Card
{
    [CreateAssetMenu(fileName = "AdditionScoreCard", menuName = "Game/Data/Blackjack/Card/AdditionScoreCard", order = 0)]
    public sealed class AdditionScoreCardData : CardDataBase
    {
        [SerializeField] private List<CardScoreData> additionScores;



        public override ICard Copy()
        {
            var convertedScore = additionScores
                .Select(score => (CardScore)score)
                .ToList();

            return new AdditionScoreCard(
                CardScore,
                convertedScore,
                FrontArt,
                BackArt
            );
        }
    }
}
