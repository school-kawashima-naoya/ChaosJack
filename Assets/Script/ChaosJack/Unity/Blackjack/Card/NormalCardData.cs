using ChaosJack.Core.Blackjack.Card;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.Card
{
    [CreateAssetMenu(fileName = "NormalCard", menuName = "Game/Data/Blackjack/Card/NormalCard", order = 0)]
    public sealed class NormalCardData : CardDataBase
    {
        public override ICard Copy()
        {
            return new NormalCard(CardScore, FrontArt, BackArt);
        }
    }
}
