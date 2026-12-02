using Board;
using UnityEngine;


// Destroys an ally piece and damages every piece around it.
public class BurstSpell : TargetingSpell
{
    public BurstSpell() : base(TargetTeam.ALLY) { }

    protected override void use_on_target(SpellContext context, IEntity target)
    {
        PieceSystem piece_system = context.system_manager.get_system<PieceSystem>();
        IBoard board = context.stage_state.board;

        PieceContext target_context = new(target, context.stage_state, context.turn_state);
        PieceContext spell_source = new(null, context.stage_state, context.turn_state);
        Vector2Int center = target.transform.pos;

        piece_system.destroy(target_context);
        for (int y = -1; y <= 1; y++)
        {
            for (int x = -1; x <= 1; x++)
            {
                if (y == 0 && x == 0)
                    continue;

                Vector2Int neighbor_pos = center + new Vector2Int(x, y);
                if (board.is_out_of_range(neighbor_pos))
                    continue;

                IEntity entity = board.get_entity(neighbor_pos);
                if (entity is not null)
                    piece_system.damage(spell_source, entity);
            }
        }
    }
}
