using System;
using UnityEngine;


public class DoubleDamageEffect : PieceEffect
{
    public override void apply_effect(IPiece piece)
    {
        base.apply_effect(piece);
        piece.on_reached += on_reached;
    }

    public override void remove_effect()
    {
        piece.on_reached -= on_reached;
    }
    
    private void on_reached()
    {
        Locator.players[1 - piece.team]?.take_damage(1);
    }
}