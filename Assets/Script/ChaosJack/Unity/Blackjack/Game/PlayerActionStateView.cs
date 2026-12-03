using ChaosJack.Core.Blackjack.Game;
using R3;
using R3.Triggers;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosJack.Unity.Blackjack.Game
{
    public sealed class PlayerActionStateView : ChaosJackViewBase, INormalGameActionView
    {
        [SerializeField] private Image _hit  ;
        [SerializeField] private Image _stand;
        [SerializeField] private ActionBetView _betActionView;

        private readonly Subject<Unit> _onStand = new();
        private readonly Subject<Unit> _onHit   = new();

        public Observable<Unit>     OnStand       => _onStand;
        public Observable<Unit>     OnHit         => _onHit  ;
        public IActionBetView       BetActionView => _betActionView;


        public void Initialize()
        {
            _stand.OnPointerClickAsObservable()
                .Subscribe(_ => _onStand.OnNext(Unit.Default))
                .RegisterTo(destroyCancellationToken);

            _hit.OnPointerClickAsObservable()
                .Subscribe(_ => _onHit.OnNext(Unit.Default))
                .RegisterTo(destroyCancellationToken);

            _betActionView.Initialize();
        }

        public void Show() => gameObject.SetActive(true);
        public void Hide() => gameObject.SetActive(false);
    }
}
