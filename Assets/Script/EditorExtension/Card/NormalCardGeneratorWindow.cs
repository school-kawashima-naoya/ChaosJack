using ChaosJack.Unity.Blackjack.Card;
using UnityEditor;

namespace EditorExtension.Card
{
    public sealed class NormalCardGeneratorWindow : CardGeneratorWindowBase<NormalCardData>
    {
        [MenuItem("Tools/CardGenerator/NormalCard")]
        public static void Open()
        {
            GetWindow<NormalCardGeneratorWindow>("NormalCard Generator");
        }
    }
}
