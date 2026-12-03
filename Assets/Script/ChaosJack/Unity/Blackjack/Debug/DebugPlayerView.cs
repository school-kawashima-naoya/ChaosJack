using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Chips;
using ChaosJack.Core.Blackjack.Debug;
using ChaosJack.Unity.Art;
using R3;
using R3.Triggers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosJack.Unity.Blackjack.Debug
{
    public sealed class DebugPlayerView : ChaosJackViewBase, IDebugPlayerView
    {
        [SerializeField] private TextMeshProUGUI  _playerNameText;
        [SerializeField] private Image            _playerImage   ;
        [SerializeField] private TextMeshProUGUI  _chipAmountText;
        [SerializeField] private Button           _addChipButton;
        [SerializeField] private Button           _decreaseChipButton;

        public Observable<Unit> OnClickAddChip      => _addChipButton     .OnPointerClickAsObservable().AsUnitObservable();
        public Observable<Unit> OnClickDecreaseChip => _decreaseChipButton.OnPointerClickAsObservable().AsUnitObservable();

        public void Show(
            string playerNameText,
            IArt playerArt,
            Chip chipAmount)
        {
            _playerNameText.text = playerNameText;
            _playerImage.sprite  = playerArt.ToSprite();
            ShowChip(chipAmount);
        }

        public void ShowChip(Chip chip)
        {
            _chipAmountText.text = "Chip: " + chip.ToString();
        }
    }
}
