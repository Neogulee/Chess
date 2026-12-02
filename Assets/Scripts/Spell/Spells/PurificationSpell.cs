using System.Collections.Generic;
using Board;
using Board.PieceEffect;


// Removes the negative effects of an ally piece.
public class PurificationSpell : TargetingSpell
{
    public PurificationSpell() : base(TargetTeam.ALLY) { }

    protected override void use_on_target(SpellContext context, IEntity target)
    {
        PieceEffectSystem piece_effect_system = context.system_manager.get_system<PieceEffectSystem>();
        Piece piece = target.get_component<Piece>();
        PieceContext piece_context = new(target, context.stage_state, context.turn_state);

        foreach (var effect in new List<IPieceEffect>(piece.effects))
            if (effect.info.value < 0)
                piece_effect_system.remove_effect(piece_context, effect);
    }
}
