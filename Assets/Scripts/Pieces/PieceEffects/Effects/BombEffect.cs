using UnityEngine;


public class BombEffect : PieceEffect
{
    private IPiece attacker = null;
    private bool is_destroyed = false;

    public override void apply_effect(IPiece piece)
    {
        base.apply_effect(piece);
        piece.pre_damage_handlers.Add(pre_damage_handler);
        piece.on_destroyed += on_destroyed;
    }

    public override void remove_effect()
    {
        base.remove_effect();
        piece.pre_damage_handlers.Remove(pre_damage_handler);
        piece.on_destroyed -= on_destroyed;
    }

    private bool pre_damage_handler((IPiece attacker, bool damage) args)
    {
        attacker = args.attacker;
        return args.damage;
    }
    
    private void on_destroyed()
    {
        is_destroyed = true;
        attacker.on_post_attack += on_post_attack;
    }

    private void on_post_attack()
    {
        if (!is_destroyed)
            return;
            
        attacker?.take_damage(piece);
        attacker.on_post_attack -= on_post_attack;
    }
}