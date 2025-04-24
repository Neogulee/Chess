using System;
using System.Collections.Generic;
using UnityEngine;


public interface IBoardTransform
{
    public Vector2Int pos { get; set; }
    public IBoard board { get; }
    public IMoveStrategy move_strategy { get; set; }
    public void update();
    public void add_component(IBoardComponent component);
    public T get_component<T>() where T : IBoardComponent;
    public void destroy();
    public bool is_out_of_range(Vector2Int dir, Axis axis=Axis.XY);
    public BoardTransform check_dir(Vector2Int dir);
    public bool move(Vector2Int dir);
    public bool move_to(Vector2Int pos);
    
    public event Action<Vector2Int, Vector2Int> on_moved, on_failed_move; // (last_pos, dir), (target_pos, dir)
}


public interface IBoardComponent
{
    public BoardTransform board_transform { get; set; }
    public void update();
}


public class BoardTransform : IBoardTransform
{
    public Vector2Int pos { get; set; }
    public IBoard board { get; private set; }
    public IMoveStrategy move_strategy { get; set; } = new DefaultMoveStrategy();
    private Dictionary<Type, IBoardComponent> components = new();
    
    public event Action<Vector2Int, Vector2Int> on_moved, on_failed_move;
    public event Action destroyed;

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
        Type key = component.GetType();
        if (components.ContainsKey(key))
            throw new Exception(string.Format("Component {0} already exists.", key.ToString()));
        
        components[key] = component;
        component.board_transform = this;
    }

    public T get_component<T>() where T : IBoardComponent
    {
        Type key = typeof(T);
        if (components.ContainsKey(key))
            return (T)components[key];
        return default;
    }
    
    public bool is_out_of_range(Vector2Int dir, Axis axis=Axis.XY)
    {
        Vector2Int target = move_strategy.calculate_pos(board, pos, dir);
        return board.is_out_of_range(target, axis);
    }

    public BoardTransform check_dir(Vector2Int dir)
    {
        Vector2Int target = move_strategy.calculate_pos(board, pos, dir);
        return board.get_transform(target);
    }

    public bool move(Vector2Int dir)
    {
        Vector2Int target = move_strategy.calculate_pos(board, pos, dir);
        if (!board.is_available_pos(target)) {
            on_failed_move?.Invoke(target, dir);
            return false;
        }
     
        Vector2Int last_pos = pos;   
        pos = target;
        on_moved?.Invoke(last_pos, dir);
        return true;
    }

    public bool move_to(Vector2Int target)
    {
        return move(target - pos);
    }
}
