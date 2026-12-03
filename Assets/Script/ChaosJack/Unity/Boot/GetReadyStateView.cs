using ChaosJack.Core.Art;
using ChaosJack.Core.Boot;
using ChaosJack.Unity.Art;
using R3;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ChaosJack.Unity.Boot
{
    public sealed class GetReadyStateView : ChaosJackViewBase, IGetReadyStateView
    {
        [SerializeField] private GameObject       _root;
        [SerializeField] private SelectDeckView   _selectDeckView;
        [SerializeField] private SelectDealerView _selectDealerView;

        public Observable<int> OnSelectDeck   => _selectDeckView  .OnSelect;
        public Observable<int> OnSelectDealer => _selectDealerView.OnSelect;


        public void Show(
            IReadOnlyList<IArt> selectableDecks,
            IReadOnlyList<IArt> selectableDealers)
        {
            _root.SetActive(true);
            _selectDeckView  .Show(selectableDecks  .Select(art => art.ToSprite()).ToList());
            _selectDealerView.Show(selectableDealers.Select(art => art.ToSprite()).ToList());
        }

        public void Hide()
        {
            _root.SetActive(false);
        }
    }
}
