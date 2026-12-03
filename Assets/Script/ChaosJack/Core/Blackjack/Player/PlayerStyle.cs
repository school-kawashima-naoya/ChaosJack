using ChaosJack.Core.Blackjack.Card;

namespace ChaosJack.Core.Blackjack.Player
{
    /// <summary>
    /// 配られるカードを伏せて受け取るか
    /// </summary>
    public enum FaceDownDeal
    {
        Never,
        AllBeforeTurn,
        SecondCardBeforeTurn,
    }

    /// <summary>
    /// プレイヤーの種類ごとに違う所
    /// </summary>
    public sealed record PlayerStyle(IActionDecider Decider)
    {
        public FaceDownDeal FaceDownDeal        { get; init; } = FaceDownDeal.Never;
        public CardScore    InitScore           { get; init; } = new(0);
        /// <summary>番の最初に、求められた額の何倍を賭けるか</summary>
        public int          BetMultiplier       { get; init; } = 1;
        public bool         ResetsChipEachMatch { get; init; }

        public static PlayerStyle Human() => new(new InputActionDecider());

        // 胴元なので、チップは持ち越さず、勝負ごとに最初の額に戻す
        public static PlayerStyle NormalDealer(CardScore standScore) => new(new StandAtScoreDecider(standScore))
        {
            FaceDownDeal        = FaceDownDeal.SecondCardBeforeTurn,
            ResetsChipEachMatch = true,
        };

        public static PlayerStyle AutoDealer(CardScore standScore) => new(new StandAtScoreDecider(standScore))
        {
            FaceDownDeal = FaceDownDeal.AllBeforeTurn,
        };

        // スタンドせずに引き続ける。バーストした時点で NormalGame が勝負を終える
        public static PlayerStyle InfiniteActionDealer() => new(new AlwaysHitDecider())
        {
            FaceDownDeal = FaceDownDeal.AllBeforeTurn,
        };

        public static PlayerStyle InitMinusDealer(CardScore initScore, CardScore standScore, int betMultiplier)
            => new(new StandAtScoreDecider(standScore))
            {
                FaceDownDeal  = FaceDownDeal.AllBeforeTurn,
                InitScore     = initScore,
                BetMultiplier = betMultiplier,
            };
    }
}
