using System;
using UnityEngine;


public class PieceCardView : CardView
{
    private SpriteRenderer piece_renderer;
    private PieceInfo piece_info;
    public void init(PieceInfo piece_info)
    {
        this.piece_info = piece_info;
        piece_renderer = transform.Find("Image").GetComponent<SpriteRenderer>();
        piece_renderer.sprite = piece_info.white_sprite;
    }
}
