using UnityEngine;


namespace Board
{
    public interface IMoveStrategy
    {
        public Vector2Int calculate_pos(IBoard board, Vector2Int pos, Vector2Int dir);
    }


    public class DefaultMoveStrategy : IMoveStrategy
    {
        public Vector2Int calculate_pos(IBoard board, Vector2Int pos, Vector2Int dir)
        {
            return pos + dir;
        }
    }


    public class PassOverMoveStrategy : IMoveStrategy
    {
        public Vector2Int calculate_pos(IBoard board, Vector2Int pos, Vector2Int dir)
        {
            Vector2Int new_pos = pos + dir;
            new_pos.x = (new_pos.x % board.width + board.width) % board.width;
            return new_pos;
        }
    }
}