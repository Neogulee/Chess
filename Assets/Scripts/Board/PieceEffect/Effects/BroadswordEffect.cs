using UnityEngine;


namespace Board.PieceEffect
{
    // Attacks also hit the enemies on both sides of the target.
    public class BroadswordEffect : PieceEffect, IPostAttackHandler
    {
        private static readonly Vector2Int[] SIDES = { Vector2Int.right, Vector2Int.left };

        public void on_post_attack(PieceContext context, IEntity target, AttackResult result, MoveRequest request)
        {
            // Bumping into a piece that is not attacked (e.g. an ally) is not an attack.
            if (result == AttackResult.NONE)
                return;

            PieceSystem piece_system = system_manager.get_system<PieceSystem>();
            IBoard board = context.stage_state.board;
            Vector2Int center = target.transform.pos;
            foreach (Vector2Int side in SIDES)
            {
                Vector2Int pos = center + side;
                if (board.is_out_of_range(pos))
                    continue;

                IEntity entity = board.get_entity(pos);
                if (entity is not null && entity != context.entity
                        && PieceSystem.is_hostile(context.piece, entity.get_component<Piece>()))
                    piece_system.attack(context, entity);
            }
        }
    }
}
