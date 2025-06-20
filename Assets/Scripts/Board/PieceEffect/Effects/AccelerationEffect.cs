using System;
using UnityEngine;


namespace Board.PieceEffect
{
    public class BroadAttackEffect : PieceEffect, IAppliedHandler
    {
        public void on_applied(PieceContext context)
        {
            context.turn_state.remain_placements++;
        }
    }
}