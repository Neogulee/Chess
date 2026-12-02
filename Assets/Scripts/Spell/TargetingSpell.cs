using System;
using Board;


[Flags]
public enum TargetTeam
{
    ALLY = 1,
    ENEMY = 2,
    ALL = 3
}

public abstract class TargetingSpell : Spell
{
    protected readonly TargetTeam target_team;

    protected TargetingSpell(TargetTeam target_team)
    {
        this.target_team = target_team;
    }

    public override bool check_available(SpellContext context)
    {
        Piece piece = get_target(context)?.get_component<Piece>();
        if (piece is null || piece.is_destroyed)
            return false;

        if (target_team.HasFlag(TargetTeam.ALLY) && context.player.team == piece.team)
            return check_target(context, piece);

        if (target_team.HasFlag(TargetTeam.ENEMY) && context.player.team != piece.team)
            return check_target(context, piece);

        return false;
    }

    public override void use(SpellContext context)
    {
        if (check_available(context))
            use_on_target(context, get_target(context));
    }

    // Extra conditions on a target of the right team.
    protected virtual bool check_target(SpellContext context, Piece piece)
    {
        return true;
    }

    protected abstract void use_on_target(SpellContext context, IEntity target);

    private static IEntity get_target(SpellContext context)
    {
        return context.stage_state?.board?.get_entity(context.pos);
    }
}
