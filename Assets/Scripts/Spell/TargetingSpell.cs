using System;
using Board;
using UnityEngine;


[Flags]
public enum TargetTeam
{
    ALLY = 1,
    ENEMY = 2,
    ALL = 3
}

public abstract class TargetingSpell : Spell
{
    protected TargetTeam target_team;

    public TargetingSpell(TargetTeam target_team)
    {
        this.target_team = target_team;
    }

    public override bool check_available(SpellContext context)
    {
        IEntity entity = context.stage_state?.board?.get_entity(context.pos);
        if (entity is null)
            return false;

        Piece piece = entity.get_component<Piece>();
        if (piece is null)
            return false;

        if (target_team.HasFlag(TargetTeam.ALLY) && context.player.team == piece.team)
            return true;

        if (target_team.HasFlag(TargetTeam.ENEMY) && context.player.team != piece.team)
            return true;

        return false;
    }

    public override void use(SpellContext context)
    {
        if (!check_available(context))
            return;

        IEntity entity = context.stage_state.board.get_entity(context.pos);
        use_on_target(context, entity);
    }

    public abstract void use_on_target(SpellContext state, IEntity target);
}