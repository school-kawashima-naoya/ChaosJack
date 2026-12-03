using Cysharp.Threading.Tasks;

namespace ChaosJack.Core.Scene
{
    /// <summary>
    /// シーンを切り替えるあいだ、画面を覆って隠す
    /// </summary>
    public interface IScreenFadeView
    {
        public UniTask FadeOutAsync();
        public UniTask FadeInAsync ();
    }
}
