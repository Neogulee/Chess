using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;



namespace Board.PieceEffect
{
    public static class PieceEffectIconManager
    {
        private const string EFFECT_CLASS_SUFFIX = "Effect";
        private static readonly TMP_SpriteAsset effect_sprite_asset = TMP_Settings.defaultSpriteAsset;

        public static string get_icon_string(PieceEffectInfo effect)
        {
            string emoji_name = effect.name[..^EFFECT_CLASS_SUFFIX.Length].ToLower();
            if (effect_sprite_asset.spriteCharacterTable.Find(x => x.name == emoji_name) is not null)
                return "<sprite name=\"" + emoji_name + "\">";
            return "";
        }

        public static string get_icon_string(List<IPieceEffect> effects)
        {
            return get_icon_string(effects.Select(x => x.info).ToList());
        }

        public static string get_icon_string(List<PieceEffectInfo> effects)
        {
            return string.Join("", effects.Select(x => get_icon_string(x)));
        }
    }
}