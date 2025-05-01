using System;
using UnityEngine;


public class PainEffect : PieceEffect
{
    public override void apply_effect(IPiece piece)
    {
        base.apply_effect(piece);
        piece.on_destroyed += on_destroyed;
    }

    public override void remove_effect()
    {
        base.remove_effect();
        piece.on_destroyed -= on_destroyed;
    }
    
    private void on_destroyed()
    {
        Locator.players[piece.team]?.take_damage(1);
    }
}