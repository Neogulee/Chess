using Board;
using UnityEngine;


public class MoveSpell : TargetingSpell
{
    public MoveSpell() : base(TargetTeam.ALLY) { }

    public override void use_on_target(SpellContext context, IEntity target)
    {
        PieceSystem piece_system = context.system_manager.get_system<PieceSystem>();
        PieceContext piece_context = new(target, context.stage_state, context.turn_state);

        piece_system.move(piece_context);
        context.turn_state.remain_placements++;
    }
}