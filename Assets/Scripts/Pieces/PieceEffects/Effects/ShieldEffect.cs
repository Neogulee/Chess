using UnityEngine;


public class ShieldEffect : PieceEffect
{
    private bool shield = true;
    public override void apply_effect(IPiece piece)
    {
        base.apply_effect(piece);
        piece.pre_damage_handlers.Add(pre_damage_handler);
    }

    public override void remove_effect()
    {
        base.remove_effect();
        piece.pre_damage_handlers.Remove(pre_damage_handler);
    }

    private bool pre_damage_handler((IPiece attacker, bool damage) args)
    {
        (IPiece attacker, bool damage) = args;

        if (!shield)
            return damage;
        if (damage)
            shield = false;
        return false;
    }
}