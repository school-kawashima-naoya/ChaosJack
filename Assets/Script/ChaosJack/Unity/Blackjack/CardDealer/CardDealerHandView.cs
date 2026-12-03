using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Threading;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.CardDealer
{
    public sealed class CardDealerHandView : ChaosJackViewBase
    {
        [SerializeField] private SpriteRenderer _holdingItemView;
        [SerializeField] private float          _dealCardMoveHandDuration_secs;
        [SerializeField] private AudioSource    _dealSound;


        public void SetHandItem(Sprite holdItemSprite)
        {
            _holdingItemView.sprite = holdItemSprite;
        }

        public void ClearHandItem()
        {
            _holdingItemView.sprite = null;
        }

        public async UniTask DealCardAsync(
            Vector3 targetPosition,
            Quaternion targetRotation,
            CancellationToken token)
        {
            using var linkedCts = CreateLinkedTokenSource(token);

            _dealSound.Play();
            var moveTask = transform
                .DOMove(targetPosition, _dealCardMoveHandDuration_secs)
                .ToUniTask(cancellationToken: linkedCts.Token);

            var rotateTask = transform
                .DORotateQuaternion(targetRotation, _dealCardMoveHandDuration_secs)
                .ToUniTask(cancellationToken: linkedCts.Token);

            await UniTask.WhenAll(moveTask, rotateTask);
        }
    }
}
