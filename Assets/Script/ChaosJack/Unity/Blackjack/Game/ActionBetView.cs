using ChaosJack.Core.Blackjack.Chips;
using ChaosJack.Core.Blackjack.Game;
using R3;
using R3.Triggers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosJack.Unity.Blackjack.Game
{
    public sealed class ActionBetView : ChaosJackViewBase, IActionBetView
    {
        [SerializeField] private Image _betButton;
        [SerializeField] private Slider _betValueSlider;
        [SerializeField] private TextMeshProUGUI _betValueText;

        private readonly Subject<Chip> _onBet = new();
        public Observable<Chip> OnBet => _onBet;


        public void Initialize()
        {
            _betButton.OnPointerClickAsObservable()
                      .Subscribe(_ => Bet())
                      .RegisterTo(destroyCancellationToken);

            _betValueSlider.onValueChanged.AddListener(OnSliderValueChanged);
        }

        public void SetMaxBet(Chip maxBet)
        {
            _betValueSlider.maxValue = maxBet.AsPrimitive();
        }

        private void OnSliderValueChanged(float value)
        {
            _betValueText.text = ((int)value).ToString();
        }


        private void Bet()
        {
            Hide();
            _onBet.OnNext(new Chip((int)_betValueSlider.value));
        }

        private void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
