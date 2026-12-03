using R3;

namespace ChaosJack.Core.Blackjack.Game
{
    public interface IMatchResultView
    {
        public Observable<Unit> OnClickTitleButton    { get; }
        public Observable<Unit> OnClickNextGameButton { get; }

        public void Show(GameResult result);
        public void Hide();
    }
}
