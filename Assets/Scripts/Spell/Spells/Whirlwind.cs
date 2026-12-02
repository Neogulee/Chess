using Board;
using UnityEngine;


// Blows the target enemy back as far as possible towards its own side.
// A forced move: the target's own move effects (sleep, charge, ...) do not apply.
public class WhirlwindSpell : TargetingSpell
{
    public WhirlwindSpell() : base(TargetTeam.ENEMY) { }

    protected override void use_on_target(SpellContext context, IEntity target)
    {
        IBoard board = context.stage_state.board;
        Piece piece = target.get_component<Piece>();
        Vector2Int pos = target.transform.pos;
        int backward = -board.get_dir(piece.team);

        for (int distance = board.height - 1; distance > 0; distance--)
        {
            Vector2Int target_pos = pos + new Vector2Int(0, backward * distance);
            if (board.is_out_of_range(target_pos) || board.get_entity(target_pos) is not null)
                continue;

            PieceSystem piece_system = context.system_manager.get_system<PieceSystem>();
            piece_system.displace(new PieceContext(target, context.stage_state, context.turn_state), target_pos - pos);
            return;
        }
    }
}
