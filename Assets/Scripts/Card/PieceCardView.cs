using System;
using Board.PieceEffect;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class PieceCardView : CardView
{
    private Image piece_image;
    private PieceCard piece_card;
    private TextMeshProUGUI effect_icons;
    public override void init(Card card)
    {
        base.init(card);
        piece_card = (PieceCard)card;
        piece_image = transform.Find("Image").GetComponent<Image>();
        piece_image.sprite = piece_card.piece_info.white_sprite;
        effect_icons = transform.Find("Effects").GetComponent<TextMeshProUGUI>();

        piece_card.on_effects_updated += update_effect_icons;
        update_effect_icons();
    }

    void OnDestroy()
    {
        if (piece_card is not null)
            piece_card.on_effects_updated -= update_effect_icons;
    }

    public void update_effect_icons()
    {
        effect_icons.text = PieceEffectIconManager.get_icon_string(piece_card.piece_effects);
    }
}
