using Board;
using Board.PieceEffect;
using UnityEngine;


public class ShieldSpell : Spell
{
    public ShieldSpell() : base() { }

    public override bool check_available(SpellContext context)
    {
        return true;
    }

    public override void use(SpellContext context)
    {
        PieceEffectSystem piece_effect_system = context.system_manager.get_system<PieceEffectSystem>();
        IBoard board = context.stage_state.board;
        foreach (var entity in board.get_entities())
        {
            Piece piece = entity.get_component<Piece>();
            if (piece is null || piece.team != context.player.team)
                continue;

            PieceContext piece_context = new(
                entity,
                context.stage_state,
                context.turn_state
            );
            piece_effect_system.apply_effect(piece_context, PieceEffectPool.get_info<ShieldEffect>());
        }
    }
}