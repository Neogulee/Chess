using UnityEngine;


public class ShieldEffect : PieceEffect
{
    private bool shield = true;
    public override void apply_effect(IPiece piece)
    {
        base.apply_effect(piece);
        piece.on_before_damage.Add(on_before_damage);
    }

    public override void remove_effect()
    {
        piece.on_before_damage.Remove(on_before_damage);
    }

    private bool on_before_damage((IPiece attacker, bool damage) args)
    {
        (IPiece attacker, bool damage) = args;

        if (!shield)
            return damage;
        if (damage)
            shield = false;
        return false;
    }
}