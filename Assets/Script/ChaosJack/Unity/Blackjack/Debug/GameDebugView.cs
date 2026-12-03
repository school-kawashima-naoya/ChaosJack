using UnityEngine;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
using Alchemy.Inspector;
using ChaosJack.Core.Blackjack.Debug;
using System.Collections.Generic;
#endif

namespace ChaosJack.Unity.Blackjack.Debug
{
#if UNITY_EDITOR || DEVELOPMENT_BUILD
    public sealed class GameDebugView : ChaosJackViewBase, IGameDebugView
    {
        [SerializeField] private RectTransform _debugPlayerParent;
        [SerializeField, AssetsOnly] private DebugPlayerView _debugPlayerPrefab;
        [SerializeField] private List<DebugPlayerView> _debugPlayers;


        public IReadOnlyList<DebugPlayerView> DebugPlayers => _debugPlayers;



        public IDebugPlayerView CreateDebugPlayerView()
        {
            var debugPlayer = Instantiate(_debugPlayerPrefab, _debugPlayerParent);
            _debugPlayers.Add(debugPlayer);
            return debugPlayer;
        }
    }
#else
    // リリースビルドにはデバッグ機能を入れないので、シーンに置いてあるデバッグ用の UI をオブジェクトごと消す
    public sealed class GameDebugView : ChaosJackViewBase
    {
        private void Awake() => Destroy(gameObject);
    }
#endif
}