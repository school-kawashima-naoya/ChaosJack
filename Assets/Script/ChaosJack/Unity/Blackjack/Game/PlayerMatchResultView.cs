using ChaosJack.Core.Blackjack.Chips;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosJack.Unity.Blackjack.Game
{
    public record PlayerMatchViewDTO(Sprite Sprite, string Name, Chip Chip);

    public sealed class PlayerMatchResultView : ChaosJackViewBase
    {
        [SerializeField] private Image _image;
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _resultText;
        [SerializeField] private TextMeshProUGUI _chipText;


        private void Show(PlayerMatchViewDTO matchView)
        {
            _image.sprite  = matchView.Sprite;
            _nameText.text = matchView.Name;
            _chipText.text = matchView.Chip.ToString();
        }

        public void ShowWin(PlayerMatchViewDTO matchView)
        {
            Show(matchView);
            _resultText.text = "Win";
        }
        
        public void ShowDraw(PlayerMatchViewDTO matchView)
        {
            Show(matchView);
            _resultText.text = "Draw";
        }

        public void ShowLose(PlayerMatchViewDTO matchView)
        {
            Show(matchView);
            _resultText.text = "Lose";
        }
    }
}
