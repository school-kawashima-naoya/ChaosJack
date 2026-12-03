using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace ChaosJack.Unity.Camera
{
    public sealed class GameCameraView : ChaosJackViewBase
    {
        [Header("Shake Settings")]
        [SerializeField] private float _duration = 0.3f;
        [SerializeField] private float _strength = 0.5f;
        [SerializeField] private int _vibrato = 20;

        [SerializeField] private UnityEngine.Camera _camera;

        public async UniTaskVoid ShakeAsync()
        {
            await _camera.transform
                .DOShakePosition(_duration, _strength, _vibrato)
                .SetEase(Ease.OutQuad)
                .ToUniTask(cancellationToken: destroyCancellationToken);
        }
    }
}