using Cysharp.Threading.Tasks;
using System.Threading;

namespace ChaosJack.Core.Scene
{
    /// <summary>
    /// Unity のシーンを読み込み、そのシーンの処理 (IScene) を作って返す
    /// </summary>
    public interface ISceneLoader
    {
        public UniTask<IScene> LoadSceneAsync(CancellationToken token, IGameSceneManageable sceneManage);
        public SceneType LoadSceneType { get; }
    }

    /// <summary>
    /// Unity のシーンを破棄する
    /// </summary>
    public interface ISceneUnloader
    {
        public UniTask UnloadSceneAsync(CancellationToken token);
        public SceneType UnloadSceneType { get; }
    }
}
