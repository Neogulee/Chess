using System;
using UnityEngine;


namespace Board.PieceEffect
{
    public class DrawEffect : PieceEffect, IAppliedHandler
    {
        public void on_applied(PieceContext context)
        {
            context.stage_state.get_card_manager(context.piece.team).draw(1);
        }
    }
}