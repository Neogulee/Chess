using Board;


// The target ally makes one regular move. Does not use up the placement of the turn.
public class MoveSpell : TargetingSpell
{
    public MoveSpell() : base(TargetTeam.ALLY) { }

    protected override void use_on_target(SpellContext context, IEntity target)
    {
        PieceSystem piece_system = context.system_manager.get_system<PieceSystem>();
        piece_system.move(new PieceContext(target, context.stage_state, context.turn_state));
        context.turn_state.remain_placements++;
    }
}
