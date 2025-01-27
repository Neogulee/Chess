using System;
using UnityEngine;


public class PieceCardView : CardView
{
    private SpriteRenderer piece_renderer;
    private PieceCard piece_card;
    public override void init(Card card)
    {
        base.init(card);
        piece_card = (PieceCard)card;
        piece_renderer = transform.Find("Image").GetComponent<SpriteRenderer>();
        piece_renderer.sprite = piece_card.piece_info.white_sprite;
    }

    void OnMouseEnter()
    {
        Locator.event_manager.notify(new CardMouseEnterEvent(piece_card));
    }
    
    void OnMouseExit()
    {
        Locator.event_manager.notify(new CardMouseExitEvent(piece_card));
    }
}
