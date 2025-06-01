using System;
using UnityEngine;


namespace Board.PieceEffect
{
    public class SleepEffect : PieceEffect, IPreMoveHandler
    {
        private bool is_delayed = false;

        public void on_pre_move(PieceContext context, ref bool will_move)
        {
            if (!will_move || is_delayed)
                return;

            is_delayed = true;
            will_move = false;
        }
    }
}