using DG.Tweening;
using TMPro;
using UnityEngine;

namespace ChaosJack.Unity.UI
{
    /// <summary>
    /// 数が変わったとき、前の数から新しい数まで数え上げて出す文字
    /// </summary>
    [RequireComponent(typeof(TMP_Text))]
    public sealed class CountUpText : MonoBehaviour
    {
        [SerializeField] private float _countDuration_secs = 0.4f;

        private TMP_Text _text;
        private Tween    _countTween;
        private int      _shownValue;
        private bool     _hasShown;


        private void Awake()
        {
            _text = GetComponent<TMP_Text>();
        }

        public void Show(int value)
        {
            _countTween?.Kill();

            // 最初の数はすぐに出す。0 から数え上げると、シーンを開くたびにチップが増えたように見える
            if (!_hasShown)
            {
                _hasShown = true;
                SetShownValue(value);
                return;
            }

            _countTween = DOTween
                .To(() => _shownValue, SetShownValue, value, _countDuration_secs)
                .SetLink(gameObject);
        }

        private void SetShownValue(int value)
        {
            _shownValue = value;
            _text.text  = value.ToString();
        }
    }
}
