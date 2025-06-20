using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Board;


public interface IStageRule
{
    public void init(IStageState stage_state, Team target_team);
    public IStageRule clone();
}


public abstract class StageRule : IStageRule
{
    protected IStageState stage_state = null;
    protected Team target_team = Team.NONE;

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