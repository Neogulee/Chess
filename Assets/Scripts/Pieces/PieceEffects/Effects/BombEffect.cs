using UnityEngine;


public class BombEffect : PieceEffect
{
    private IPiece attacker = null;

    public override void apply_effect(IPiece piece)
    {
        base.apply_effect(piece);
        piece.on_before_damage.Add(on_before_damage);
        piece.on_destroyed += on_destroyed;
    }

    public override void remove_effect()
    {
        piece.on_before_damage.Remove(on_before_damage);
        piece.on_destroyed -= on_destroyed;
    }

    private bool on_before_damage((IPiece attacker, bool damage) args)
    {
        attacker = args.attacker;
        return args.damage;
    }
    
    private void on_destroyed()
    {
        attacker?.take_damage(piece);
    }
}