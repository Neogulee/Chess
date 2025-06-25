using UnityEngine;


public interface ISpell
{
    public bool check_available(IStageState stage_state, ITurnState turn_state, IPlayer player, Vector2Int pos);
    public void use(IStageState stage_state, ITurnState turn_state, IPlayer player, Vector2Int pos);
    public ISpell clone();
}


public abstract class Spell : ISpell
{
    public abstract bool check_available(IStageState stage_state, ITurnState turn_state, IPlayer player, Vector2Int pos);
    public abstract void use(IStageState stage_state, ITurnState turn_state, IPlayer player, Vector2Int pos);
    public ISpell clone()
    {
        return (ISpell)MemberwiseClone();
    }
}