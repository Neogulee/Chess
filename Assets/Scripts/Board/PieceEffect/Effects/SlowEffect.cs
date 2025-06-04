using System;
using UnityEngine;


namespace Board.PieceEffect
{
    public class SlowEffect : PieceEffect, IPreMoveHandler
    {
        private bool is_moved_last = false;

        public void on_pre_move(PieceContext context, ref bool will_move)
        {
            if (!will_move)
                return;
            
            will_move = !is_moved_last;
            is_moved_last = !is_moved_last;
        }
    }
}