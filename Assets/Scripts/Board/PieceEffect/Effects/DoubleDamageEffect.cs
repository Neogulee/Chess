using System;
using UnityEngine;


namespace Board.PieceEffect
{
    public class DoubleDamageEffect : PieceEffect, IReachedHandler
    {
        public void on_reached(PieceContext context)
        {
            context.stage_state.get_player(context.piece.team.get_opponent())?.take_damage(1);
        }
    }
}