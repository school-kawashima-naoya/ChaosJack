using R3;
using R3.Triggers;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosJack.Unity.Boot
{
    public sealed class SelectDeckView : ChaosJackViewBase
    {
        [SerializeField] private List<Image> _decks;


        /// <summary>クリックされたデッキの番号</summary>
        public Observable<int> OnSelect => Observable.Merge(
            _decks.Select((deck, index) => deck.OnPointerClickAsObservable().Select(_ => index)).ToArray());


        public void Show(IReadOnlyList<Sprite> selectableCardDeckSprites)
        {
            for (int i = 0; i < _decks.Count; i++)
            {
                if (i < selectableCardDeckSprites.Count)
                {
                    _decks[i].OnPointerClickAsObservable().Subscribe(_ => Hide()).RegisterTo(destroyCancellationToken);
                    _decks[i].sprite = selectableCardDeckSprites[i];
                    _decks[i].gameObject.SetActive(true);
                }
                else
                {
                    _decks[i].gameObject.SetActive(false);
                }
            }
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
