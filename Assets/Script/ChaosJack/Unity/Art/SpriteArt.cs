using ChaosJack.Core.Art;
using UnityEngine;

namespace ChaosJack.Unity.Art
{
    public sealed class SpriteArt : IArt
    {
        public Sprite Sprite { get; }

        public SpriteArt(Sprite sprite)
        {
            Sprite = sprite;
        }
    }
}
