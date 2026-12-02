using Board;


public enum TurnPhase
{
    // The player may place pieces and use spells.
    ACTION,
    // The turn ended and pieces are moving. No input is accepted.
    RESOLVING,
}


public interface ITurnState
{
    public Team turn_on_team { get; }
    public int remain_placements { get; set; }
    public TurnPhase phase { get; set; }
    public bool can_act(Team team);
}


public class TurnState : ITurnState
{
    public Team turn_on_team { get; }
    public int remain_placements { get; set; }
    public TurnPhase phase { get; set; } = TurnPhase.ACTION;

    public TurnState(Team turn_on_team, int remain_placements)
    {
        this.turn_on_team = turn_on_team;
        this.remain_placements = remain_placements;
    }

    public bool can_act(Team team)
    {
        return team == turn_on_team && phase == TurnPhase.ACTION && remain_placements > 0;
    }
}
