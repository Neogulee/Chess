using System;
using UnityEngine;


public class SlowEffect : PieceEffect
{
    private bool is_moved_last = true;
    public override void apply_effect(IPiece piece)
    {
        base.apply_effect(piece);
        piece.pre_move_handlers.Add(pre_move_handler);
    }

    public override void remove_effect()
    {
        base.remove_effect();
        piece.pre_move_handlers.Remove(pre_move_handler);
    }
    
    private bool pre_move_handler(bool will_move)
    {
        if (!will_move)
            return false;

        return is_moved_last = !is_moved_last;
    }
}