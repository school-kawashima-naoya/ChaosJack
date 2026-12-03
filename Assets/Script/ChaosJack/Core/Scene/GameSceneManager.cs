using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace ChaosJack.Core.Scene
{
    public sealed class GameSceneManager : IGameSceneManageable, IDisposable
    {
        private readonly IReadOnlyCollection<ISceneLoader  > sceneLoaders;
        private readonly IReadOnlyCollection<ISceneUnloader> sceneUnloaders;
        private readonly IScreenFadeView screenFade;
        private readonly Dictionary<SceneType, IScene> currentScenes;
        private readonly CancellationTokenSource disposeTokenSource;
        private bool isDisposed;


        public GameSceneManager(
            IReadOnlyCollection<ISceneLoader  > sceneLoaders  ,
            IReadOnlyCollection<ISceneUnloader> sceneUnloaders,
            IScreenFadeView screenFade)
        {
            this.sceneLoaders    = sceneLoaders;
            this.sceneUnloaders  = sceneUnloaders;
            this.screenFade      = screenFade;
            currentScenes        = new();
            disposeTokenSource = new();
        }

        public void Dispose()
        {
            if (isDisposed) return;
            isDisposed = true;

            disposeTokenSource.Cancel ();
            disposeTokenSource.Dispose();
            foreach (var scene in currentScenes.Values)
            {
                scene.Dispose();
            }
            currentScenes.Clear();
        }

        
        public void Initialize()
        {
            LoadFirstSceneAsync().Forget();
        }

        private async UniTask LoadFirstSceneAsync()
        {
            await LoadSceneAsync(SceneType.Boot);
            await screenFade.FadeInAsync();
        }

        public void Update()
        {
            foreach (var scene in currentScenes.Values)
            {
                scene.Update();
            }
        }

        public async UniTask ChangeSceneAsync(SceneType from, SceneType to)
        {
            await screenFade.FadeOutAsync();
            await LoadSceneAsync  (SceneType.Loading);
            await UnloadSceneAsync(from);
            await LoadSceneAsync  (to);
            await UnloadSceneAsync(SceneType.Loading);
            await screenFade.FadeInAsync();
        }

        private async UniTask LoadSceneAsync(SceneType addSceneType)
        {
            var sceneLoader = sceneLoaders.Where(scene => scene.LoadSceneType == addSceneType).First();
            var loadedScene = await sceneLoader.LoadSceneAsync(disposeTokenSource.Token, this);
            currentScenes.Add(sceneLoader.LoadSceneType, loadedScene);
            LibCore.Debug.Log("SceneをLoad: ", sceneLoader.LoadSceneType);
            foreach (var scene in currentScenes)
            {
                LibCore.Debug.Log("現在のScene: ", scene.Key);
            }
            loadedScene.Enter();
        }

        private async UniTask UnloadSceneAsync(SceneType removeSceneType)
        {
            var sceneUnloader = sceneUnloaders.Where(scene => scene.UnloadSceneType == removeSceneType).First();
            await sceneUnloader.UnloadSceneAsync(disposeTokenSource.Token);
            var unloadScene = currentScenes[removeSceneType];
            currentScenes.Remove(sceneUnloader.UnloadSceneType);
            LibCore.Debug.Log("SceneをUnLoad: ", sceneUnloader.UnloadSceneType);
            foreach (var scene in currentScenes)
            {
                LibCore.Debug.Log("現在のScene: ", scene.Key);
            }
            unloadScene.Exit();
            unloadScene.Dispose();
        }
    }
}