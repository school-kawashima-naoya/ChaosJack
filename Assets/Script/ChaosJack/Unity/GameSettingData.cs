using ChaosJack.Core.Blackjack;
using ChaosJack.Core.Blackjack.Game;
using ChaosJack.Unity.Blackjack.CardDeck;
using ChaosJack.Unity.Blackjack.Game;
using ChaosJack.Unity.Blackjack.Player;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ChaosJack.Unity
{
    [CreateAssetMenu(fileName = "GameSetting", menuName = "Game/Data/GameSetting", order = 0)]
    public sealed class GameSettingData : ScriptableObject
    {
        [Header("Scene")]
        [SerializeField] private string bootSceneName;
        [SerializeField] private string loadingSceneName;
        [SerializeField] private string blackjackSceneName;

        [Header("Blackjack")]
        [SerializeField] private List<PlayerDataBase>       initPlayers;
        [SerializeField] private List<DealerPlayerDataBase> selectableDealerPlayers;
        [SerializeField] private List<CardDeckDataBase>     selectableCardDecks;
        [SerializeField] private GameRuleData               gameRule;

        public string BootSceneName      => bootSceneName;
        public string LoadingSceneName   => loadingSceneName;
        public string BlackjackSceneName => blackjackSceneName;

        public GameGetReadyContext CreateGetReadyContext()
            => new(
                initPlayers            .Select(player => player.CopyPlayer()).ToList(),
                selectableDealerPlayers.Select(dealer => dealer.CopyDealer()).ToList(),
                selectableCardDecks    .Select(deck   => deck  .Copy())      .ToList());

        public GameRule CreateGameRule() => gameRule.Copy();
    }
}
