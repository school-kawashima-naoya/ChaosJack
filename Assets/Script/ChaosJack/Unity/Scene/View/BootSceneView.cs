using ChaosJack.Core.Boot;
using ChaosJack.Unity.Boot;
using UnityEngine;

namespace ChaosJack.Unity.Scene.View
{
    public sealed class BootSceneView : ChaosJackViewBase, IBootSceneView
    {
        [SerializeField] private GetReadyStateView _getReadyStateView;


        public IGetReadyStateView GetReadyStateView => _getReadyStateView;
    }
}
