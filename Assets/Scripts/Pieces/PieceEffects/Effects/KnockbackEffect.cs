using System;
using UnityEngine;


public class KnockbackEffect : PieceEffect
{
    public override void apply_effect(IPiece piece)
    {
        base.apply_effect(piece);
        piece.on_pre_attack += on_pre_attack;
    }

    public override void remove_effect()
    {
        base.remove_effect();
        piece.on_pre_attack -= on_pre_attack;
    }

    private void on_pre_attack(IPiece target)
    {
        BoardTransform target_transform = target.board_transform;
        Vector2Int pos = piece.board_transform.pos;
        Vector2Int target_pos = target_transform.pos;
        Vector2Int dir = target_pos - pos;
        dir = new(Math.Sign(dir.x), Math.Sign(dir.y));
        
        if (target_transform.is_out_of_range(dir)) {
            target.take_damage(target);
            return;
        }

        target.move(new() { dir });
    }
}