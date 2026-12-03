using UnityEngine;
using UnityEngine.UI;

namespace ChaosJack.Unity.Loading
{
    public sealed class ImageAnimation : MonoBehaviour
    {
        [SerializeField] private Image _targetImage;
        [SerializeField] private Sprite[] _frames;
        [SerializeField] private float _interval = 0.1f;
        [SerializeField] private bool _playOnStart = false;
        [SerializeField] private bool _loop = true;

        private float _timer;
        private int _index;
        private bool _playing;

        private void Reset()
        {
            _targetImage = GetComponent<Image>();
        }

        private void Start()
        {
            if (_playOnStart)
                Play();
        }

        private void Update()
        {
            if (!_playing || _frames == null || _frames.Length == 0)
                return;

            _timer += Time.deltaTime;

            if (_timer >= _interval)
            {
                _timer -= _interval;
                _index++;

                if (_index >= _frames.Length)
                {
                    if (_loop)
                        _index = 0;
                    else
                    {
                        _index = _frames.Length - 1;
                        _playing = false;
                    }
                }

                _targetImage.sprite = _frames[_index];
            }
        }

        public void Play()
        {
            if (_frames == null || _frames.Length == 0)
                return;

            _playing = true;
            _timer = 0f;
            _index = 0;
            _targetImage.sprite = _frames[0];
        }

        public void Stop()
        {
            _playing = false;
        }

        public void SetFrames(Sprite[] newFrames, float newInterval, bool newLoop)
        {
            _frames = newFrames;
            _interval = newInterval;
            _loop = newLoop;
        }
    }
}