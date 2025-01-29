using System.Collections.Generic;
using UnityEngine;


public interface IBoard
{
    public int width { get; }
    public int height { get; }
    public bool is_out_of_range(Vector2Int pos);
    public bool is_available_pos(Vector2Int pos);
    public void add(BoardTransform target);
    public void remove(BoardTransform target);
    public BoardTransform get_transform(Vector2Int pos);
    public List<Vector2Int> get_placable_pos();
}

public class Board : IBoard
{
    [SerializeField] public int width { get; private set; } = 3;
    [SerializeField] public int height { get; private set; } = 5;
    private List<BoardTransform> transforms = new();

    public bool is_out_of_range(Vector2Int pos)
    {
        return pos.x < 0 || pos.y < 0 || pos.x >= width || pos.y >= height;
    }
    
    public bool is_available_pos(Vector2Int pos)
    {
        return get_transform(pos) == null;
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
    
    public List<Vector2Int> get_placable_pos()
    {
        return new List<Vector2Int>() {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(2, 0)
        };
    }
}
