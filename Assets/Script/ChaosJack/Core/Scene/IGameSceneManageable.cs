using Cysharp.Threading.Tasks;

namespace ChaosJack.Core.Scene
{
    public interface IGameSceneManageable
    {
        /// <summary>
        /// 画面を覆ってロード画面をはさみ、from のシーンを to のシーンに切り替える。
        /// 途中で from のシーン (呼んだ側) が閉じられて Dispose されても最後まで切り替えるため、CancellationToken は受け取らない
        /// </summary>
        public UniTask ChangeSceneAsync(SceneType from, SceneType to);
    }
}
