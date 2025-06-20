using System;
using UnityEngine;


namespace Board.PieceEffect
{
    public class BroadswordEffect : PieceEffect, IPostAttackHandler
    {
        public void on_post_attack(PieceContext context, IEntity target)
        {
            PieceSystem piece_system = system_manager.get_system<PieceSystem>();
            IBoard board = system_manager.board;
            foreach (var dir in new[] { Vector2Int.right, Vector2Int.left })
            {
                Vector2Int pos = target.transform.pos + dir;
                if (board.is_out_of_range(pos))
                    continue;

                var entity = board.get_entity(pos);
                if (entity is not null && context.piece.target_team.HasFlag(entity.get_component<Piece>().team))
                    piece_system.attack(context, entity);
            }
        }
    }
}