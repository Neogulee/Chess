using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


[Flags]
public enum Axis
{
    X = 1,
    Y = 2,
    XY = X | Y
}


public interface IBoard
{
    public int width { get; }
    public int height { get; }
    public void update();
    public void add(BoardTransform target);
    public void remove(BoardTransform target);
    public BoardTransform get_transform(Vector2Int pos);
    public List<Vector2Int> get_placable_pos(Team team);
    public int get_back_rank(Team team);
    public bool is_back_rank(Team team, int y);
    public bool is_out_of_range(Vector2Int pos, Axis axis=Axis.XY);
    public bool is_available_pos(Vector2Int pos);
}


public class Board : IBoard
{
    [SerializeField] public int width { get; private set; } = 3;
    [SerializeField] public int height { get; private set; } = 6;
    private List<BoardTransform> transforms = new();
    
    public void update()
    {
        transforms.Sort((a, b) => {
            if (a.pos.y != b.pos.y)
                return (a.pos.y < b.pos.y ^ Locator.stage_manager.turn_on_team == Team.WHITE) ? -1 : 1;
            if (a.pos.x != b.pos.x)
                return a.pos.x < b.pos.x ? -1 : 1;
            return 0;
        });
        List<BoardTransform> temp = new(transforms);
        foreach (BoardTransform transform in temp)
            transform.update();
    }

    public void add(BoardTransform target)
    {
        transforms.Add(target);    
    }

    public void remove(BoardTransform target)
    {
        transforms.Remove(target);
    }

    public BoardTransform get_transform(Vector2Int pos)
    {
        foreach (BoardTransform t in transforms)
            if (t.pos == pos)
                return t;
        return null;
    }
    
    public List<Vector2Int> get_placable_pos(Team team)
    {
        List<Vector2Int> ret = new();
        int y = get_back_rank(team);
        for (int x = 0; x < width; x++)
        {
            Vector2Int pos = new(x, y);
            if (is_available_pos(pos))
                ret.Add(pos);
        }
        return ret;
    }
    
    public int get_back_rank(Team team)
    {
        return team == Team.WHITE ? 0 : height - 1;
    }

    public bool is_back_rank(Team team, int y)
    {
        return y == get_back_rank(team);
    }

    public bool is_out_of_range(Vector2Int pos, Axis axis=Axis.XY)
    {
        bool ret = false;
        if (axis.HasFlag(Axis.X))
            ret |= pos.x < 0 || pos.x >= width;
        if (axis.HasFlag(Axis.Y))
            ret |= pos.y < 0 || pos.y >= height;
        return ret;
    }
    
    public bool is_available_pos(Vector2Int pos)
    {
        return !is_out_of_range(pos) && get_transform(pos) == null;
    }
}
