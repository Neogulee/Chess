using System;
using UnityEngine;


namespace Board.PieceEffect
{
    public class FlipEffect : PieceEffect, IAppliedHandler
    {
        public void on_applied(PieceContext context)
        {
            context.piece.is_flipped = true;
        }
    }
}