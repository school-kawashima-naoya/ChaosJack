using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.CardDealer;
using ChaosJack.Unity.Art;
using ChaosJack.Unity.Blackjack.Player;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;


namespace ChaosJack.Unity.Blackjack.CardDealer
{
    public sealed class CardDealerView : ChaosJackViewBase, ICardDealerView
    {
        [SerializeField] private Transform          _deckTransform;
        [SerializeField] private CardDealerHandView _hand    ;
        private IReadOnlyList<PlayerView>           _playerViews;


        public void Initialize(IReadOnlyList<PlayerView> playerViews)
        {
            _playerViews = playerViews;
        }

        public async UniTask DealCardAsync(int playerIndex, IArt cardArt, CancellationToken token)
        {
            var playerView = _playerViews[playerIndex];

            _hand.SetHandItem(cardArt.ToSprite());
            _hand.transform.SetPositionAndRotation(_deckTransform.position, _deckTransform.rotation);
            await _hand.DealCardAsync(
                playerView.CardViews.transform.position,
                playerView.CardViews.transform.rotation,
                token);

            _hand.ClearHandItem();
        }
    }
}
