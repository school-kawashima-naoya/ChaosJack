using System;
using System.Threading;

namespace ChaosJack.Core.Scene
{
    /// <summary>
    /// Sceneの基底クラス
    /// </summary>
    public abstract class SceneBase<ViewT> : IScene
    {
        protected readonly ViewT                view;
        protected readonly IGameSceneManageable sceneManage;
        private   readonly CancellationTokenSource disposeTokenSource = new();
        private bool isDisposed;

        protected CancellationToken DisposeToken => disposeTokenSource.Token;


        protected SceneBase(ViewT view, IGameSceneManageable sceneManage)
        {
            this.view        = view;
            this.sceneManage = sceneManage;
        }

        public virtual void Enter () { }
        public virtual void Update() { }
        public virtual void Exit  () { }

        public void Dispose()
        {
            if (isDisposed) return;
            isDisposed = true;

            disposeTokenSource.Cancel();
            disposeTokenSource.Dispose();
        }
    }
}
