using Board;
using UnityEngine;


public class BurstSpell : TargetingSpell
{
    public BurstSpell() : base(TargetTeam.ALLY) { }

    public override void use_on_target(SpellContext context, IEntity target)
    {
        PieceSystem piece_system = context.system_manager.get_system<PieceSystem>();
        Piece piece = target.get_component<Piece>();

        PieceContext piece_context = new(target, context.stage_state, context.turn_state);
        for (int y = -1; y <= 1; y++)
        {
            for (int x = -1; x <= 1; x++)
            {
                if (y == 0 && x == 0)
                    continue;

                Vector2Int neighbor_pos = context.pos + new Vector2Int(x, y);
                IEntity entity = piece_context.stage_state.board.get_entity(neighbor_pos);
                if (entity is null)
                    continue;

                Piece neighbor = entity.get_component<Piece>();
                if (neighbor is null)
                    continue;

                piece_system.attack(piece_context, entity);
            }
        }
        piece_system.destroy(piece_context);
    }
}