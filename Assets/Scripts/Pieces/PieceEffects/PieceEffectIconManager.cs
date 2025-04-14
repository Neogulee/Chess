using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public interface IPieceEffectIconManager
{
    public string get_icon_string(List<IPieceEffect> effects);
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
        string text = "";
        foreach (var effect in effects)
        {
            string emoji_name = effect.GetType().Name[..^EFFECT_CLASS_SUFFIX.Length].ToLower();
            if (effect_sprite_asset.spriteCharacterTable.Find(x => x.name == emoji_name) is not null)
                text += "<sprite name=\"" + emoji_name + "\">";
        }
        return text;
    }
}