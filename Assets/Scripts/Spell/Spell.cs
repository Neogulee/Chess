using Board;
using UnityEngine;


public class SpellContext
{
    public ISystemManager system_manager;
    public IStageState stage_state;
    public ITurnState turn_state;
    public IPlayer player;
    public Vector2Int pos;

    public SpellContext(
        ISystemManager system_manager,
        IStageState stage_state,
        ITurnState turn_state,
        IPlayer player,
        Vector2Int pos)
    {
        this.system_manager = system_manager;
        this.stage_state = stage_state;
        this.turn_state = turn_state;
        this.player = player;
        this.pos = pos;
    }
}


public interface ISpell
{
    public bool check_available(SpellContext context);
    public void use(SpellContext context);
    public ISpell clone();
}


public abstract class Spell : ISpell
{
    public abstract bool check_available(SpellContext context);
    public abstract void use(SpellContext context);
    public ISpell clone()
    {
        return (ISpell)MemberwiseClone();
    }
}