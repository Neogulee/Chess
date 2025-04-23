using System;
using UnityEngine;


public class DrawEffect : PieceEffect
{
    public override void apply_effect(IPiece piece)
    {
        base.apply_effect(piece);
        Locator.card_manager.draw(1);
    }
}