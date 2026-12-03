using ChaosJack.Core.Scene;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace ChaosJack.Unity.Scene.View
{
    public sealed class ScreenFadeView : ChaosJackViewBase, IScreenFadeView
    {
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private float       _fadeDuration_secs = 0.3f;


        private void Awake()
        {
            SetAlpha(_canvasGroup.alpha);
        }

        public UniTask FadeOutAsync()
        {
            _canvasGroup.blocksRaycasts = true;
            return FadeAsync(1f);
        }

        public async UniTask FadeInAsync()
        {
            await FadeAsync(0f);
            _canvasGroup.blocksRaycasts = false;
        }

        private UniTask FadeAsync(float alpha)
        {
            return DOTween
                .To(() => _canvasGroup.alpha, SetAlpha, alpha, _fadeDuration_secs)
                .ToUniTask(cancellationToken: destroyCancellationToken);
        }

        // 音も一緒に下げて、BGM が急に切れないようにする
        private void SetAlpha(float alpha)
        {
            _canvasGroup.alpha   = alpha;
            AudioListener.volume = 1f - alpha;
        }
    }
}
