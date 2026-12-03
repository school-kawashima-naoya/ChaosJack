// 出典: 次の記事 (kan.kikuchi さん) をもとに書いた
// https://kan-kikuchi.hatenablog.com/entry/WindowSizeAdjuster

using UnityEngine;

namespace ChaosJack.Unity.Camera
{
    /// <summary>
    /// ウィンドウの縦横比を 16:9 に保つ。ウィンドウの大きさを変えられるデスクトップのビルドでだけ直す
    /// </summary>
    public sealed class FixedCameraAspect
    {
        private const float ASPECT_RATIO        = 16f / 9f;
        private const float ALLOWED_RATIO_ERROR = 0.1f;
        // ウィンドウの大きさを変えている途中に何度も直さないよう、この間隔でだけ見る
        private const float CHECK_INTERVAL_SECS = 1f;

        private int   _lastWidth;
        private int   _lastHeight;
        private float _untilNextCheck_secs = CHECK_INTERVAL_SECS;

        public void Initialize()
        {
            _lastWidth  = Screen.width;
            _lastHeight = Screen.height;
        }

        public void Update()
        {
            _untilNextCheck_secs -= Time.unscaledDeltaTime;
            if (_untilNextCheck_secs > 0)
                return;
            _untilNextCheck_secs = CHECK_INTERVAL_SECS;

            int width  = Screen.width;
            int height = Screen.height;
            if (Mathf.Abs(ASPECT_RATIO - width / (float)height) > ALLOWED_RATIO_ERROR)
            {
                // 幅と高さのうち、大きく動かされた方はそのままにして、もう一方を合わせる
                var keepWidth = Mathf.Abs(_lastWidth - width) > Mathf.Abs(_lastHeight - height);
                if (keepWidth)
                    SetWindowSize(width, Mathf.RoundToInt(width / ASPECT_RATIO));
                else
                    SetWindowSize(Mathf.RoundToInt(height * ASPECT_RATIO), height);
            }

            _lastWidth  = width;
            _lastHeight = height;
        }

        private static void SetWindowSize(int width, int height)
        {
#if UNITY_STANDALONE && !UNITY_EDITOR
            Screen.SetResolution(width, height, false);
#endif
        }
    }
}
