using ChaosJack.Core.Art;

namespace ChaosJack.Core.Blackjack.Tests.Fakes
{
    /// <summary>
    /// 名前だけを持つテスト用の絵。失敗したときのメッセージで見分けられるように名前を出す
    /// </summary>
    public sealed class FakeArt : IArt
    {
        private readonly string name;

        public FakeArt(string name)
        {
            this.name = name;
        }

        public override string ToString() => name;
    }
}
