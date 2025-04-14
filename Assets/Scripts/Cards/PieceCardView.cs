using System;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;


public class PieceCardView : CardView
{
    private SpriteRenderer piece_renderer;
    private PieceCard piece_card;
    private TextMeshPro effect_icons;
    public override void init(Card card)
    {
        base.init(card);
        piece_card = (PieceCard)card;
        piece_renderer = transform.Find("Image").GetComponent<SpriteRenderer>();
        piece_renderer.sprite = piece_card.piece_info.white_sprite;
        effect_icons = transform.Find("Effects").GetComponent<TextMeshPro>();

        piece_card.on_effects_updated += update_effect_icons;
        update_effect_icons();
    }

    public void update_effect_icons()
    {
        effect_icons.text = Locator.piece_effect_icon_manager.get_icon_string(piece_card.piece_effects);
    }
}
