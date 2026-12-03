using ChaosJack.Core.Scene;

namespace ChaosJack.Core.Loading
{
    public sealed class LoadingScene : SceneBase<ILoadingSceneView>
    {
        public LoadingScene(ILoadingSceneView view, IGameSceneManageable sceneManage) : base(view, sceneManage)
        {
        }
    }
}
