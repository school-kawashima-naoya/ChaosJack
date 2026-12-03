using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ChaosJack.Unity.UI
{
    /// <summary>
    /// 押すたびに _enableView の表示・非表示を切り替えるボタン
    /// </summary>
    [RequireComponent(typeof(Button))]
    public sealed class ToggleActiveButton : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private bool _isEnable = false;
        [SerializeField] private GameObject _enableView;


        public void OnPointerClick(PointerEventData eventData)
        {
            _isEnable = !_isEnable;
            _enableView.SetActive(_isEnable);
        }
    }
}
