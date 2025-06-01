using System;
using UnityEngine;


namespace Board.PieceEffect
{
    public class PainEffect : PieceEffect, IDestroyedHandler
    {
        public void on_destroyed(PieceContext context)
        {
            context.stage_state.get_player(context.piece.team)?.take_damage(1);
        }
    }
}