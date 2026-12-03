using ObservableCollections;

namespace ChaosJack.Core.Blackjack.Game.History
{
    public sealed class ResultHistory
    {
        private readonly ObservableList<GameResult> histories = new();

        public IReadOnlyObservableList<GameResult> Histories => histories;



        public void Add(GameResult result)
        {
            histories.Add(result);
        }
    }
}
