using Board;
using UnityEngine;


public class WhirlwindSpell : TargetingSpell
{
    public WhirlwindSpell() : base(TargetTeam.ENEMY) { }

    public override void use_on_target(SpellContext context, IEntity target)
    {
        PieceSystem piece_system = context.system_manager.get_system<PieceSystem>();
        PieceContext piece_context = new(target, context.stage_state, context.turn_state);
        IBoard board = context.stage_state.board;
        Vector2Int pos = context.pos;
        Piece piece = target.get_component<Piece>();

        for (int y = board.height - 1; y >= 0; y--)
        {
            Vector2Int dir = new Vector2Int(0, y);
            Vector2Int target_pos = pos - board.get_dir(piece.team) * dir;
            if (board.is_out_of_range(target_pos) || board.get_entity(target_pos) is not null)
                continue;

            piece_system.move(piece_context, new() { -dir });
            break;
        }
    }
}