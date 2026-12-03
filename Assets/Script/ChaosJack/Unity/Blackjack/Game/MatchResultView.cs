using ChaosJack.Core.Blackjack.Game;
using ChaosJack.Unity.Blackjack.Player;
using R3;
using R3.Triggers;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosJack.Unity.Blackjack.Game
{
    public sealed class MatchResultView : ChaosJackViewBase, IMatchResultView
    {
        private IReadOnlyList<PlayerView> _playerViews;

        [SerializeField] private Image _titleButton  ;
        [SerializeField] private Image _nextGameButton;
        private Observable<Unit> _onClickTitleButton  ;
        private Observable<Unit> _onClickNextGameButton;

        public Observable<Unit> OnClickTitleButton   => _onClickTitleButton;
        public Observable<Unit> OnClickNextGameButton => _onClickNextGameButton;


        public void Initialize(IReadOnlyList<PlayerView> playerViews)
        {
            _playerViews = playerViews;

            _onClickNextGameButton = _nextGameButton.OnPointerClickAsObservable().AsUnitObservable();
            _onClickTitleButton    = _titleButton   .OnPointerClickAsObservable().AsUnitObservable();
        }

        public void Show(GameResult result)
        {
            gameObject.SetActive(true);
            foreach (var winner in result.Winners) _playerViews[winner.Index].ShowWin ();
            foreach (var drawer in result.Drawers) _playerViews[drawer.Index].ShowDraw();
            foreach (var loser  in result.Losers ) _playerViews[loser .Index].ShowLose();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
