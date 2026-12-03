using ChaosJack.Core.Blackjack;
using ChaosJack.Core.Scene;
using Cysharp.Threading.Tasks;
using R3;
using System.Linq;

namespace ChaosJack.Core.Boot
{
    public sealed class BootScene : SceneBase<IBootSceneView>
    {
        private readonly GameGetReadyContext getReadyContext;

        public BootScene(
            IBootSceneView view,
            IGameSceneManageable sceneManage,
            GameGetReadyContext getReadyContext)
            : base(view, sceneManage)
        {
            this.getReadyContext = getReadyContext;
        }

        public override void Enter()
        {
            view.GetReadyStateView.Show(
                getReadyContext.SelectableCardDecks.Select(cardDeck => cardDeck.Art).ToList(),
                getReadyContext.SelectableDealerPlayers.Select(dealerPlayer => dealerPlayer.Art).ToList());

            getReadyContext.OnReadyStateCompleted.Take(1).Subscribe(_ =>
            {
                sceneManage.ChangeSceneAsync(SceneType.Boot, SceneType.Blackjack).Forget();
            }).RegisterTo(DisposeToken);

            SubscribeViewEventToModel();
        }

        private void SubscribeViewEventToModel()
        {
            var getReadyView = view.GetReadyStateView;

            getReadyView.OnSelectDeck
                .Subscribe(index => getReadyContext.SelectCardDeck(getReadyContext.SelectableCardDecks[index]))
                .RegisterTo(DisposeToken);

            getReadyView.OnSelectDealer
                .Subscribe(index => getReadyContext.SelectDealerPlayer(getReadyContext.SelectableDealerPlayers[index]))
                .RegisterTo(DisposeToken);
        }
    }
}
