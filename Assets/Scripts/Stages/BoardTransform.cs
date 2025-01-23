using UnityEngine;


public interface IBoardTransform
{
    public Vector2Int pos { get; set; }
    public IBoard board { get; }
    public void destroy();
    public void init(IBoard board);
    public BoardTransform check_dir(Vector2Int dir);
    public bool move(Vector2Int dir);
    public bool jump(Vector2Int target); 
}

public class BoardTransform : MonoBehaviour, IBoardTransform
{
    public Vector2Int pos { get; set; }
    public IBoard board { get; private set; }
    public void init(IBoard board)
    {
        this.board = board;
    }

    public void destroy()
    {
        board.remove(this);
        Destroy(gameObject);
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
