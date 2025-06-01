using System;
using UnityEngine;


namespace Board.PieceEffect
{
    public class AccelerationEffect : PieceEffect, IAppliedHandler
    {
        public void on_applied(PieceContext context)
        {
            context.turn_state.remain_placements++;
        }
    }
}