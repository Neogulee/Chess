using System;
using UnityEngine;


public class FlipEffect : PieceEffect
{
    public override void apply_effect(IPiece piece)
    {
        base.apply_effect(piece);
        piece.is_flipped = true;
    }
}