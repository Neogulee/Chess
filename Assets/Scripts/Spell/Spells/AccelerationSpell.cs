using Board;
using Board.PieceEffect;
using UnityEngine;


public class AccelerationSpell : Spell
{
    public AccelerationSpell() : base() { }

    public override bool check_available(SpellContext context)
    {
        return true;
    }

    public override void use(SpellContext context)
    {
        context.turn_state.remain_placements += 2;
    }
}