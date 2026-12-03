using ChaosJack.Core.Blackjack.Card;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.Card
{
    public sealed class CardGroupView : ChaosJackViewBase, ICardGroupView
    {
        private CardViewFactory _cardViewFactory;

        [SerializeField] private List<CardView> _cardViews;
        [SerializeField] private float _zRotationOffsetPerCard = 30.0f;
        [SerializeField] private TextMeshProUGUI _scoreText;
        [SerializeField] private float _forwardOffsetPerCard = 1.0f;

        public IReadOnlyList<CardView> CardViews => _cardViews;


        public void Initialize(CardViewFactory cardViewFactory)
        {
            _cardViewFactory = cardViewFactory;
        }

        public ICardView CreateCardView()
        {
            var cardView = _cardViewFactory.Create();
            AddCardView(cardView);
            return cardView;
        }

        private void AddCardView(CardView cardView)
        {
            int index = _cardViews.Count;

            transform.GetPositionAndRotation(out Vector3 position, out Quaternion baseRot);

            float zOffset = _zRotationOffsetPerCard * index;
            Quaternion offsetRot = Quaternion.Euler(0f, 0f, zOffset);
            Quaternion finalRot = baseRot * offsetRot;

            // 後から配ったカードが前に重なるように、1 枚ごとに手前へずらす
            Vector3 forwardOffset = transform.forward * (-_forwardOffsetPerCard * index);
            Vector3 finalPos = position + forwardOffset;

            cardView.transform.SetPositionAndRotation(finalPos, finalRot);
            cardView.transform.SetParent(transform, true);

            _cardViews.Add(cardView);
        }

        public void ShowScore(CompositeCardScore score)
        {
            _scoreText.text = score.ToString();
        }
    }
}