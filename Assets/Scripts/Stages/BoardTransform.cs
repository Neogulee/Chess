using System;
using System.Collections.Generic;
using UnityEngine;


public interface IBoardTransform
{
    public event Action<Vector2Int> moved, jumped;
    public Vector2Int pos { get; set; }
    public IBoard board { get; }
    public void update();
    public void add_component(IBoardComponent component);
    public T get_component<T>() where T : IBoardComponent;
    public void destroy();
    public BoardTransform check_dir(Vector2Int dir);
    public bool move(Vector2Int dir);
    public bool move_to(Vector2Int pos);
    public bool jump(Vector2Int pos); 
}


public interface IBoardComponent
{
    public BoardTransform board_transform { get; set; }
    public void update();
}

public interface ITransformListener
{
    public void on_move();
    public void on_jump();
}

public class BoardTransform : IBoardTransform
{
    public event Action<Vector2Int> moved, jumped, is_failed_move;
    public event Action destroyed;
    public Vector2Int pos { get; set; }
    public IBoard board { get; private set; }
    private Dictionary<Type, IBoardComponent> components = new();
    public BoardTransform(IBoard board, Vector2Int pos)
    {
        this.board = board;
        this.pos = pos;
        board.add(this);
    }
    
    public void update()
    {
        foreach (IBoardComponent component in components.Values)
            component.update();
    }

    public void destroy()
    {
        destroyed?.Invoke();
        board.remove(this);
    }

    public void add_component(IBoardComponent component)
    {
        System.Type key = component.GetType();
        if (components.ContainsKey(key))
            throw new System.Exception(string.Format("Component {0} already exists.", key.ToString()));
        
        components[key] = component;
        component.board_transform = this;
    }

    public T get_component<T>() where T : IBoardComponent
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
        return move_to(pos + dir);
    }

    public bool move_to(Vector2Int pos)
    {
        if (!board.is_available_pos(pos)) {
            is_failed_move?.Invoke(pos);
            return false;
        }
     
        Vector2Int last_pos = this.pos;   
        this.pos = pos;
        moved?.Invoke(last_pos);
        return true;
    }

    public bool jump(Vector2Int pos)
    {
        if (!board.is_available_pos(pos)) {
            is_failed_move?.Invoke(pos);
            return false;
        }

        Vector2Int last_pos = this.pos;
        this.pos = pos;
        jumped?.Invoke(last_pos);
        return true;
    }
}
