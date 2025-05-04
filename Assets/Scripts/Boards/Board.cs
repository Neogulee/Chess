using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;


[Flags]
public enum Axis
{
    X = 1,
    Y = 2,
    XY = X | Y
}


public interface IPrePlacementHandler : IHandler
{
    public List<Vector2Int> handle_pre_placement(List<Vector2Int> positions, Team team);
}


public interface IBoard
{
    public int width { get; }
    public int height { get; }
    public List<BoardTransform> transforms { get; }
    public void update();
    public void add(BoardTransform target);
    public void remove(BoardTransform target);
    public BoardTransform get_transform(Vector2Int pos);
    public List<Vector2Int> get_placable_pos(HandlerManager<IPrePlacementHandler> handlers, Team team);
    public int get_back_rank(Team team);
    public int get_dir(Team team);
    public bool is_back_rank(Team team, int y);
    public bool is_out_of_range(Vector2Int pos, Axis axis=Axis.XY);
    public bool is_available_pos(Vector2Int pos);
}


public class Board : IBoard
{
    [SerializeField] public int width { get; private set; } = 4;
    [SerializeField] public int height { get; private set; } = 6;
    public List<BoardTransform> transforms { get; } = new();
    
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
    
    public List<Vector2Int> get_placable_pos(HandlerManager<IPrePlacementHandler> handlers, Team team)
    {
        List<Vector2Int> positions = new();
        int y = get_back_rank(team);
        for (int x = 0; x < width; x++)
            positions.Add(new(x, y));
        
        foreach (var handler in handlers)
            positions = handler.handle_pre_placement(positions, team);
        
        positions = positions.Where(x => is_available_pos(x)).ToList();
        return positions;
    }
    
    public int get_back_rank(Team team)
    {
        return team == Team.WHITE ? 0 : height - 1;
    }

    public int get_dir(Team team)
    {
        return team == Team.WHITE ? 1 : -1;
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
