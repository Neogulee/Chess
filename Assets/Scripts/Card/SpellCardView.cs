using System;
using Board.PieceEffect;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class SpellCardView : CardView
{
    private Image spell_image;
    private TextMeshProUGUI description;
    public override void init(Card card)
    {
        if (card is not SpellCard spell_card)
            return;

        base.init(card);

        var info = spell_card.spell_info;
        spell_image = transform.Find("Image").GetComponent<Image>();
        spell_image.sprite = info.sprite;
        // description = transform.Find("Description").GetComponent<TextMeshProUGUI>();
        // description.text = info.description;
    }
}
