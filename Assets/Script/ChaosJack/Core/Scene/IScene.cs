using System;

namespace ChaosJack.Core.Scene
{
    public interface IScene : IDisposable
    {
        // Sceneに入った際に呼ばれる
        public void Enter ();
        // Sceneに入っている間、毎フレーム呼ばれる
        public void Update();
        // Sceneから出る際に呼ばれる
        public void Exit  ();
    }
}
