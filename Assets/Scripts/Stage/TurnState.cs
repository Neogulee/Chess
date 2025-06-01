using System;
using System.Collections.Generic;
using System.Linq;
using Board;
using UnityEngine;


public interface ITurnState
{
    public Team turn_on_team { get; }
    public int remain_placements { get; set; }
}


public class TurnState : ITurnState
{
    public Team turn_on_team { get; }
    public int remain_placements { get; set; }
    public TurnState(Team turn_on_team, int remain_placements)
    {
        this.turn_on_team = turn_on_team;
        this.remain_placements = remain_placements;
    }
}