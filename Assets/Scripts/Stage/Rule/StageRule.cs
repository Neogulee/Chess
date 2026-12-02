using Board;


public interface IStageRule
{
    public Team target_team { get; }
    public void init(IStageState stage_state, Team target_team);
    public IStageRule clone();
}


public abstract class StageRule : IStageRule
{
    protected IStageState stage_state = null;
    public Team target_team { get; private set; } = Team.NONE;

    // Subscribe to stage_state (its events and card managers) here, never to global locators,
    // so that the same rule can also run inside simulations.
    public virtual void init(IStageState stage_state, Team target_team)
    {
        this.stage_state = stage_state;
        this.target_team = target_team;
    }

    public IStageRule clone()
    {
        return (IStageRule)MemberwiseClone();
    }
}


public static class StageRuleExtensions
{
    // A copy of the rule bound to another stage (e.g. a simulation).
    public static IStageRule rebind(this IStageRule rule, IStageState stage_state)
    {
        IStageRule copy = rule.clone();
        copy.init(stage_state, rule.target_team);
        return copy;
    }
}
