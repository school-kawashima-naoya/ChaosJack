using ChaosJack.Core.Blackjack.Chips;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosJack.Unity.Blackjack.Game
{
    public sealed class PlayerGameResultView : ChaosJackViewBase
    {
        [SerializeField] private Image _image;
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _chipText;



        public void Show(
            Sprite sprite,
            string name,
            Chip chip)
        {
            gameObject.SetActive(true);
            _image.sprite = sprite;
            _nameText.text = name;
            _chipText.text = chip.ToString();
        }
    }
}
