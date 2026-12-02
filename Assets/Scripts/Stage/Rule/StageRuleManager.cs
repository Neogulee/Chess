using System.Collections.Generic;
using Board;


public interface IStageRuleManager
{
    public IStageRule add(IStageRule rule, IStageState stage_state, Team target_team);
    public IStageRule create(int idx, IStageState stage_state, Team target_team = Team.ALL);
    public IStageRule create_random_rule(IStageState stage_state, Team target_team = Team.ALL);
    public IEnumerable<IStageRule> get_rules();
}


public class StageRuleManager : IStageRuleManager
{
    private readonly List<IStageRule> rules = new();

    public IStageRule add(IStageRule rule, IStageState stage_state, Team target_team)
    {
        rule.init(stage_state, target_team);
        rules.Add(rule);
        return rule;
    }

    public IStageRule create(int idx, IStageState stage_state, Team target_team = Team.ALL)
    {
        return add(StageRulePool.rules[idx].clone(), stage_state, target_team);
    }

    public IStageRule create_random_rule(IStageState stage_state, Team target_team = Team.ALL)
    {
        int cnt = StageRulePool.rules.Count;
        if (cnt > 0)
            return create(Locator.random.Next(cnt), stage_state, target_team);
        return null;
    }

    public IEnumerable<IStageRule> get_rules()
    {
        return rules;
    }
}
