using System.Linq;
using Board;


public class FlipSpell : TargetingSpell
{
    public FlipSpell() : base(TargetTeam.ALLY) { }

    // Only pieces that move sideways can be flipped.
    protected override bool check_target(SpellContext context, Piece piece)
    {
        return piece.info.moves.Any(move => move.x != 0);
    }

    protected override void use_on_target(SpellContext context, IEntity target)
    {
        Piece piece = target.get_component<Piece>();
        piece.is_flipped = !piece.is_flipped;
        context.stage_state.get_card_manager(context.player.team)?.draw();
    }
}
