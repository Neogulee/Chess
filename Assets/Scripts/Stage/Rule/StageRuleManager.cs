using System.Collections.Generic;
using Board;


public interface IStageRuleManager
{
    public IStageRule create(int idx, IStageState stage_state, Team target_team = Team.ALL);
    public IStageRule create_random_rule(IStageState stage_state, Team target_team = Team.ALL);
    public IEnumerable<IStageRule> get_rules();
}


public class StageRuleManager : IStageRuleManager
{
    private List<IStageRule> rules = new();

    public IStageRule create(int idx, IStageState stage_state, Team target_team = Team.ALL)
    {
        IStageRule rule = StageRulePool.rules[idx].clone();
        rule.init(stage_state, target_team);
        rules.Add(rule);
        return rule;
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