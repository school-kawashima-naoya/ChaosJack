using ChaosJack.Core.Art;
using UnityEngine;

namespace ChaosJack.Unity.Art
{
    public static class ArtExtensions
    {
        /// <summary>SpriteArt でない絵 (テスト用の絵など) は null にする</summary>
        public static Sprite ToSprite(this IArt art)
            => art is SpriteArt spriteArt ? spriteArt.Sprite : null;
    }
}
