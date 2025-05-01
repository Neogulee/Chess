using System;
using UnityEngine;


public class SleepEffect : PieceEffect
{
    private bool is_delayed = false;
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
        if (!will_move || is_delayed)
            return will_move;

        is_delayed = true;
        return false;
    }
}