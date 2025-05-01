using System;
using System.Collections.Generic;
using UnityEngine;


public abstract class SquaredEffect : PieceEffect, IPrePlacementHandler
{
    public int priority { get; private set; } = 1;

    public List<Vector2Int> handle_pre_placement(List<Vector2Int> positions, Team team)
    {
        List<Vector2Int> ret = new();
        foreach (var pos in positions)
            if (check_pos(pos))
                ret.Add(pos);

        return ret;
    }

    protected abstract bool check_pos(Vector2Int pos);
}


public class LightSquaredEffect : SquaredEffect
{
    protected override bool check_pos(Vector2Int pos)
    {
        return (pos.x + pos.y) % 2 == 1;
    }
}


public class DarkSquaredEffect : SquaredEffect
{
    protected override bool check_pos(Vector2Int pos)
    {
        return (pos.x + pos.y) % 2 == 0;
    }
}