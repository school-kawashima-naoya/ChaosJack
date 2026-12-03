using ChaosJack.Core.Art;
using R3;
using System.Collections.Generic;

namespace ChaosJack.Core.Boot
{
    public interface IGetReadyStateView
    {
        public Observable<int> OnSelectDeck   { get; }
        public Observable<int> OnSelectDealer { get; }

        public void Show(
            IReadOnlyList<IArt> selectableDecks,
            IReadOnlyList<IArt> selectableDealers);
    }
}
