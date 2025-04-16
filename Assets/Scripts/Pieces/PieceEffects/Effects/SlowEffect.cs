using System;
using UnityEngine;


public class SlowEffect : PieceEffect
{
    private bool is_moved_last = true;
    public override void apply_effect(IPiece piece)
    {
        base.apply_effect(piece);
        piece.on_before_moved.Add(on_before_moved);
    }

    public override void remove_effect()
    {
        piece.on_before_moved.Remove(on_before_moved);
    }
    
    private bool on_before_moved(bool will_move)
    {
        if (!will_move)
            return false;

        return is_moved_last = !is_moved_last;
    }
}