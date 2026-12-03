using ChaosJack.Core.Blackjack;
using ChaosJack.Core.Blackjack.Game.History;
using ChaosJack.Core.Boot;
using ChaosJack.Core.Loading;
using ChaosJack.Core.Scene;
using ChaosJack.Unity.Camera;
using ChaosJack.Unity.Scene.SceneLoad;
using ChaosJack.Unity.Scene.View;
using UnityEngine;

namespace ChaosJack.Unity
{
    public sealed class Game : MonoBehaviour
    {
        [SerializeField] private GameSettingData _setting;
        [SerializeField] private ScreenFadeView  _screenFade;
        private GameSceneManager _scene;
        private GameGetReadyContext _getReadyContext;
        private readonly FixedCameraAspect _fixedCameraAspect = new();
        private readonly ResultHistory _resultHistory = new();


        private void Awake()
        {
            var bootSceneLoader = new SceneLoader<BootSceneView>(
                SceneType.Boot, _setting.BootSceneName,
                (view, sceneManage) =>
                {
                    _getReadyContext = _setting.CreateGetReadyContext();
                    return new BootScene(view, sceneManage, _getReadyContext);
                });
            var loadingSceneLoader = new SceneLoader<LoadingSceneView>(
                SceneType.Loading, _setting.LoadingSceneName,
                (view, sceneManage) => new LoadingScene(view, sceneManage));
            var blackjackSceneLoader = new SceneLoader<BlackjackSceneView>(
                SceneType.Blackjack, _setting.BlackjackSceneName,
                (view, sceneManage) => new BlackjackScene(
                    sceneManage, view, _setting.CreateGameRule(), _resultHistory, _getReadyContext));

            _scene = new GameSceneManager(
                new ISceneLoader  [] { bootSceneLoader, loadingSceneLoader, blackjackSceneLoader },
                new ISceneUnloader[] { bootSceneLoader, loadingSceneLoader, blackjackSceneLoader },
                _screenFade);
        }

        private void Start()
        {
            _scene           .Initialize();
            _fixedCameraAspect.Initialize();
        }

        private void Update()
        {
            _scene           .Update();
            _fixedCameraAspect.Update();
        }

        private void OnDestroy()
        {
            _scene?.Dispose();
        }
    }
}