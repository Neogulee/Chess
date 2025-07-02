using System.Collections.Generic;
using System.Linq;
using Board;
using Board.PieceEffect;
using UnityEngine;


public class PurificationSpell : TargetingSpell
{
    public PurificationSpell() : base(TargetTeam.ALL) { }

    public override void use_on_target(SpellContext context, IEntity target)
    {
        if (!check_available(context))
            return;

        PieceEffectSystem piece_effect_system = context.system_manager.get_system<PieceEffectSystem>();
        Piece piece = target.get_component<Piece>();
        PieceContext piece_context = new(
            target,
            context.stage_state,
            context.turn_state
        );
        
        List<IPieceEffect> effects = new(piece.effects);
        foreach (var effect in effects)
            if (effect.info.value < 0)
                piece_effect_system.remove_effect(piece_context, effect);
    }
}