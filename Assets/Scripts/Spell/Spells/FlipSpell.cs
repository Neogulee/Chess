using Board;
using UnityEngine;


public class FlipSpell : TargetingSpell
{
    public FlipSpell() : base(TargetTeam.ALLY) { }

    public override bool check_available(SpellContext context)
    {
        if (!base.check_available(context))
            return false;

        Piece piece = context.stage_state.board.get_entity(context.pos).get_component<Piece>();
        foreach (var move in piece.info.moves)
            if (move.x != 0)
                return true;

        return false;
    }

    public override void use_on_target(SpellContext context, IEntity target)
    {
        if (!check_available(context))
            return;

        Piece piece = target.get_component<Piece>();
        piece.is_flipped = !piece.is_flipped;
        context.stage_state.get_card_manager(context.player.team).draw();
    }
}