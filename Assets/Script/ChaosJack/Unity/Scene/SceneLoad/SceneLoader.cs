using ChaosJack.Core.Scene;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChaosJack.Unity.Scene.SceneLoad
{
    public sealed class SceneLoader<TView> : ISceneLoader, ISceneUnloader
        where TView : MonoBehaviour
    {
        private readonly SceneType sceneType;
        private readonly string    sceneName;
        private readonly Func<TView, IGameSceneManageable, IScene> createScene;

        public SceneType LoadSceneType   => sceneType;
        public SceneType UnloadSceneType => sceneType;


        public SceneLoader(
            SceneType sceneType,
            string    sceneName,
            Func<TView, IGameSceneManageable, IScene> createScene)
        {
            this.sceneType   = sceneType;
            this.sceneName   = sceneName;
            this.createScene = createScene;
        }

        public async UniTask<IScene> LoadSceneAsync(CancellationToken token, IGameSceneManageable sceneManage)
        {
            LibCore.Debug.Log("Start LoadSceneAsync: ", sceneName);
            await SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive).ToUniTask(cancellationToken: token);
            LibCore.Debug.Log("<color=green>Complete LoadSceneAsync: ", sceneName, "</color>");
            await UniTask.Yield(PlayerLoopTiming.PostLateUpdate);

            var view = UnityEngine.Object.FindFirstObjectByType<TView>();
            return createScene(view, sceneManage);
        }

        public async UniTask UnloadSceneAsync(CancellationToken token)
        {
            LibCore.Debug.Log("Start UnloadSceneAsync: ", sceneName);
            await SceneManager.UnloadSceneAsync(sceneName).ToUniTask(cancellationToken: token);
            LibCore.Debug.Log("<color=green>Complete UnloadSceneAsync: ", sceneName, "</color>");
        }
    }
}
