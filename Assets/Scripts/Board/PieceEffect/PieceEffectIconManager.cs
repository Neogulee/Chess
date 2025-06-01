using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;



namespace Board.PieceEffect
{
    public interface IPieceEffectIconManager
    {
        public string get_icon_string(List<IPieceEffect> effects);
        public string get_icon_string(List<PieceEffectInfo> effects);
    }

    public class PieceEffectIconManager : MonoBehaviour, IPieceEffectIconManager
    {
        private const string EFFECT_CLASS_SUFFIX = "Effect";
        private TMP_SpriteAsset effect_sprite_asset;

        void Awake()
        {
            Locator.piece_effect_icon_manager = this;
            effect_sprite_asset = TMP_Settings.defaultSpriteAsset;
        }

        public string get_icon_string(List<IPieceEffect> effects)
        {
            return get_icon_string(effects.Select(x => x.info).ToList());
        }

        public string get_icon_string(List<PieceEffectInfo> effects)
        {
            string text = "";
            foreach (var effect in effects)
            {
                string emoji_name = effect.name[..^EFFECT_CLASS_SUFFIX.Length].ToLower();
                if (effect_sprite_asset.spriteCharacterTable.Find(x => x.name == emoji_name) is not null)
                    text += "<sprite name=\"" + emoji_name + "\">";
            }
            return text;
        }
    }
}