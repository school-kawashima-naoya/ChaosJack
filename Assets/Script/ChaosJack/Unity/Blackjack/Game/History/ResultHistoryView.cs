using Alchemy.Inspector;
using ChaosJack.Core.Blackjack.Game;
using ChaosJack.Core.Blackjack.Game.History;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.Game.History
{
    public sealed class ResultHistoryView : ChaosJackViewBase, IResultHistoryView
    {
        [SerializeField, AssetsOnly] private ResultHistoryItemView _resultMatchViewPrefab;
        [SerializeField] private GameObject _resultMatchViewParent;



        public void CreateResultMatchView(GameResult result)
        {
            var resultMatchView = Instantiate(_resultMatchViewPrefab, _resultMatchViewParent.transform);
            resultMatchView.Show(result);
        }
    }
}
