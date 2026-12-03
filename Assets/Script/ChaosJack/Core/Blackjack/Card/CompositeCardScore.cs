using ChaosJack.Core.Blackjack.Game;
using Cysharp.Text;
using System.Collections.Generic;
using System.Linq;

namespace ChaosJack.Core.Blackjack.Card
{
    public sealed class CompositeCardScore
    {
        public readonly struct ScoreItem
        {
            public readonly CardScore Value ;
            public readonly bool      IsHide;

            public ScoreItem(CardScore value, bool isHide)
            {
                Value  = value;
                IsHide = isHide;
            }
        }

        private readonly List<ScoreItem> basicScore    = new();
        private readonly List<ScoreItem> additionScore = new();


        /// <summary>
        /// 表向きのカードだけで取りうる点数をすべて返す。画面の表示に使う
        /// </summary>
        public IReadOnlyCollection<CardScore> VisibleScores() => PossibleScores(includeFaceDown: false);

        /// <summary>
        /// 伏せたカードも含めて取りうる点数をすべて返す。勝ち負けの判定に使う
        /// </summary>
        public IReadOnlyCollection<CardScore> Values() => PossibleScores(includeFaceDown: true);

        // 基本点の合計に、足せる点を好きな組み合わせで足した点数をすべて出す。
        // 足せる点を 1 つずつ見て、それまでに作れた点数それぞれに足したものを加えていくので、
        // 足せる点が多いカードでも全部の組み合わせを試さずに済む
        private IReadOnlyCollection<CardScore> PossibleScores(bool includeFaceDown)
        {
            var basicTotal = new CardScore(0);
            foreach (var score in basicScore)
            {
                if (includeFaceDown || !score.IsHide)
                    basicTotal += score.Value;
            }

            var results = new HashSet<CardScore> { basicTotal };
            foreach (var addition in additionScore)
            {
                if (!includeFaceDown && addition.IsHide)
                    continue;

                foreach (var score in results.ToList())
                {
                    results.Add(score + addition.Value);
                }
            }
            return results;
        }

        public void AddBasicScore(ScoreItem score)
        {
            basicScore.Add(score);
        }

        public void AddAdditionScore(ScoreItem score)
        {
            additionScore.Add(score);
        }

        public override string ToString()
        {
            using var sb = ZString.CreateStringBuilder();

            var allValues = VisibleScores().OrderBy(x => x).ToList();
            if (allValues.Count == 0)
                return "0";

            var validValues = allValues
                .Where(x => !BlackjackRule.IsBust(x))
                .ToList();

            // バーストしていない値があれば、小さい順に / でつないで出す
            if (validValues.Count > 0)
            {
                sb.Append(validValues[0]);

                for (int i = 1; i < validValues.Count; i++)
                {
                    sb.Append(" / ");
                    sb.Append(validValues[i]);
                }

                return sb.ToString();
            }

            // 全部バーストしていたら一番小さい値だけ出す
            sb.Append(allValues[0]);
            return sb.ToString();
        }
    }
}
