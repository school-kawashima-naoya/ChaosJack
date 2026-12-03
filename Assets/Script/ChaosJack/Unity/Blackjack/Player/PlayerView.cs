using ChaosJack.Core.Art;
using ChaosJack.Core.Blackjack.Card;
using ChaosJack.Core.Blackjack.Chips;
using ChaosJack.Core.Blackjack.Player;
using ChaosJack.Unity.Art;
using ChaosJack.Unity.Blackjack.Card;
using ChaosJack.Unity.Blackjack.Chips;
using ChaosJack.Unity.Camera;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Threading;
using TMPro;
using UnityEngine;

namespace ChaosJack.Unity.Blackjack.Player
{
    public sealed class PlayerView : ChaosJackViewBase, IPlayerView
    {
        [SerializeField] private SpriteRenderer  _renderer;
        [SerializeField] private TextMeshProUGUI _nameText;
        private Vector3 _betChipPos;
            
        [SerializeField] private CardGroupView _cardViews;
        [SerializeField] private GameObject _winUI ;
        [SerializeField] private GameObject _drawUI;
        [SerializeField] private GameObject _loseUI;
        [SerializeField] private GameObject _turnIndicator;
        [SerializeField] private GameObject _blackjackEffect;
        [SerializeField] private GameObject _bustEffect;
        [SerializeField] private ChipView _chipView;
        [SerializeField] private SpriteRenderer _betChipRenderer;
        [SerializeField] private float _betMoveChipDuration_secs;
        [SerializeField] private AudioSource _betSound;
        [SerializeField] private AudioSource _betLandSound;
        [SerializeField] private GameCameraView _cameraView;


        public CardGroupView CardViews => _cardViews;
        ICardGroupView IPlayerView.CardViews => _cardViews;


        public void Initialize(
            CardViewFactory cardViewFactory, 
            Quaternion rotation,
            Vector3 betChipPos,
            GameCameraView cameraView)
        {
            _cardViews.transform.rotation = rotation;
            _betChipPos = betChipPos;
            _cameraView = cameraView;

            CardViews.Initialize(cardViewFactory);
        }

        public void SetArt(IArt art)
        {
            _renderer.sprite = art.ToSprite();
        }

        public void SetName(string name)
        {
            _nameText.text = name;
        }

        public void ShowChip(Chip chip)
        {
            _chipView.Show(chip);
        }

        public void ShowWin()
        {
            _winUI.SetActive(true);
        }

        public void ShowDraw()
        {
            _drawUI.SetActive(true);
        }

        public void ShowLose()
        {
            _loseUI.SetActive(true);
        }

        public void ShowScore(CompositeCardScore totalScore)
        {
            _cardViews.ShowScore(totalScore);
        }

        public void ShowTurn(bool isTurn)
        {
            _turnIndicator.SetActive(isTurn);
        }

        public async UniTaskVoid PlayBetAsync(
            Chip betChip, 
            CancellationToken token)
        {
            _betChipRenderer.transform.position = transform.position;
            _betChipRenderer.enabled = true;
            _betSound.Play();

            using var linkedCts = CreateLinkedTokenSource(token);

            await _betChipRenderer.transform
                .DOMove(_betChipPos, _betMoveChipDuration_secs)
                .ToUniTask(cancellationToken: linkedCts.Token);

            _betChipRenderer.enabled = false;
            _betLandSound.Play();
        }

        public void PlayBlackjackEffect()
        {
            _blackjackEffect.SetActive(true);
            _cameraView.ShakeAsync().Forget();
        }

        public void PlayBustEffect()
        {
            _bustEffect.SetActive(true);
        }
    }
}