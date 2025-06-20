using System;
using UnityEngine;


namespace Board.PieceEffect
{
    public class LanceEffect : PieceEffect, IPostAttackHandler
    {
        public void on_post_attack(PieceContext context, IEntity target)
        {
            if (!target.get_component<Piece>().is_destroyed)
                return;

            PieceSystem piece_system = system_manager.get_system<PieceSystem>();
            piece_system.move(context);
        }
    }
}