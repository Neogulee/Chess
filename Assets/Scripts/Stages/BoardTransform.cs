using System.Collections.Generic;
using UnityEngine;


public interface IBoardTransform
{
    public Vector2Int pos { get; set; }
    public IBoard board { get; }
    public void add_component(IBoardComponent component);
    public T get_component<T>();
    public void destroy();
    public BoardTransform check_dir(Vector2Int dir);
    public bool move(Vector2Int dir);
    public bool jump(Vector2Int target); 
}

public interface IBoardComponent
{
    public BoardTransform board_transform { get; set; }
}

public class BoardTransform : IBoardTransform
{
    public Vector2Int pos { get; set; }
    public IBoard board { get; private set; }
    private Dictionary<System.Type, IBoardComponent> components = new();
    public BoardTransform(IBoard board, Vector2Int pos)
    {
        this.board = board;
        this.pos = pos;
        board.add(this);
    }

    public void destroy()
    {
        board.remove(this);
    }

    public void add_component(IBoardComponent component)
    {
        System.Type key = component.GetType();
        if (components.ContainsKey(key))
            throw new System.Exception(string.Format("Component {0} already exists.", key.ToString()));
        
        components[key] = component;
    }

    public T get_component<T>()
    {
        System.Type key = typeof(T);
        if (components.ContainsKey(key))
            return (T)components[key];
        return default;
    }

    public BoardTransform check_dir(Vector2Int dir)
    {
        Vector2Int new_pos = pos + dir;
        return board.get_transform(new_pos);
    }

    public bool move(Vector2Int dir)
    {
        Vector2Int new_pos = pos + dir;
        if (board.is_available_pos(new_pos))
            return false;
        
        pos = new_pos;
        return true;
    }

    public bool jump(Vector2Int target)
    {
        if (board.is_available_pos(target))
            return false;
            
        pos = target;
        return true;
    }
}
