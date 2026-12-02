using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;


namespace Board.PieceEffect
{
    public static class PieceEffectIconManager
    {
        private const string EFFECT_CLASS_SUFFIX = "Effect";

        public static string get_icon_string(PieceEffectInfo effect)
        {
            TMP_SpriteAsset sprite_asset = TMP_Settings.defaultSpriteAsset;
            if (effect == null || sprite_asset == null)
                return "";

            // Variants without their own icon (e.g. EventSleepEffect) fall back to their base effect's icon.
            for (Type type = PieceEffectPool.get_type(effect); type is not null && type != typeof(PieceEffect); type = type.BaseType)
            {
                string emoji_name = to_emoji_name(type.Name);
                if (sprite_asset.spriteCharacterTable.Exists(x => x.name == emoji_name))
                    return "<sprite name=\"" + emoji_name + "\">";
            }
            return "";
        }

        public static string get_icon_string(IEnumerable<IPieceEffect> effects)
        {
            return get_icon_string(effects.Select(x => x.info));
        }

        public static string get_icon_string(IEnumerable<PieceEffectInfo> effects)
        {
            return string.Join("", effects.Select(x => get_icon_string(x)));
        }

        private static string to_emoji_name(string class_name)
        {
            if (class_name.EndsWith(EFFECT_CLASS_SUFFIX))
                class_name = class_name[..^EFFECT_CLASS_SUFFIX.Length];
            return class_name.ToLower();
        }
    }
}
