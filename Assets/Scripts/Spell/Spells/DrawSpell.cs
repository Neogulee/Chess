using Board;
using Board.PieceEffect;
using UnityEngine;


public class DrawSpell : Spell
{
    public DrawSpell() : base() { }

    public override bool check_available(SpellContext context)
    {
        return true;
    }

    public override void use(SpellContext context)
    {
        context.stage_state.get_card_manager(context.player.team).draw(2);
    }
}