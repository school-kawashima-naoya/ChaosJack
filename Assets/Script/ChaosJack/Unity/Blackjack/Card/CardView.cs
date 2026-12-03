using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Unity.Art;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Threading;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.Card
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class CardView : ChaosJackViewBase, ICardView
    {
        [SerializeField] private float       _turnOverDuration_secs = 0.3f;
        [SerializeField] private AudioSource _turnOverSound;

        private SpriteRenderer _renderer;


        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
        }

        public void Show(IArt art)
        {
            _renderer.sprite = art.ToSprite();
        }

        public async UniTaskVoid TurnOverAsync(
            IArt art,
            CancellationToken token)
        {
            using var linkedCts = CreateLinkedTokenSource(token);

            // 縦に立って見えなくなったところで絵を差し替え、元の向きに戻す
            var faceRotation = transform.localRotation;
            var edgeRotation = faceRotation * Quaternion.Euler(0, 90, 0);
            var halfDuration = _turnOverDuration_secs / 2;
            _turnOverSound.Play();

            await transform
                .DOLocalRotateQuaternion(edgeRotation, halfDuration)
                .SetEase(Ease.InQuad)
                .ToUniTask(cancellationToken: linkedCts.Token);

            _renderer.sprite = art.ToSprite();

            await transform
                .DOLocalRotateQuaternion(faceRotation, halfDuration)
                .SetEase(Ease.OutQuad)
                .ToUniTask(cancellationToken: linkedCts.Token);
        }
    }
}
