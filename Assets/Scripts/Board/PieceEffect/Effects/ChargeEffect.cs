using System;
using UnityEngine;


namespace Board.PieceEffect
{
    public class ChargeEffect : PieceEffect, IPreMoveHandler
    {
        private bool is_charged = false;

        public void on_pre_move(PieceContext context, ref bool will_move)
        {
            if (!will_move || is_charged)
                return;

            is_charged = true;
            system_manager.get_system<PieceSystem>().move(context);
        }
    }
}