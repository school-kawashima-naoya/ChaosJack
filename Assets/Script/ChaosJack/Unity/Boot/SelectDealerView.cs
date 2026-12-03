using R3;
using R3.Triggers;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosJack.Unity.Boot
{
    public sealed class SelectDealerView : ChaosJackViewBase
    {
        [SerializeField] private List<Image> _dealers;


        /// <summary>クリックされたディーラーの番号</summary>
        public Observable<int> OnSelect => Observable.Merge(
            _dealers.Select((dealer, index) => dealer.OnPointerClickAsObservable().Select(_ => index)).ToArray());


        public void Show(IReadOnlyList<Sprite> selectableCardDealerSprites)
        {
            gameObject.SetActive(true);
            for (int i = 0; i < _dealers.Count; i++)
            {
                if (i < selectableCardDealerSprites.Count)
                {
                    _dealers[i].OnPointerClickAsObservable().Subscribe(_ => Hide()).RegisterTo(destroyCancellationToken);
                    _dealers[i].sprite = selectableCardDealerSprites[i];
                    _dealers[i].gameObject.SetActive(true);
                }
                else
                {
                    _dealers[i].gameObject.SetActive(false);
                }
            }
        }

        private void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
