using System;
using System.Collections.Generic;
using UnityEngine;


namespace Board
{
    public class TransformSystem : ISystem
    {   
        public event Action<IBoard, IEntity, Vector2Int, Vector2Int> on_moved, on_failed_move;
        
        public bool move(IBoard board, IEntity entity, Vector2Int dir)
        {
            BoardTransform transform = entity.transform;

            Vector2Int target = transform.move_strategy.calculate_pos(board, transform.pos, dir);
            if (!board.is_available_pos(target)) {
                on_failed_move?.Invoke(board, entity, target, dir);
                return false;
            }
     
            Vector2Int last_pos = transform.pos;   
            transform.pos = target;
            on_moved?.Invoke(board, entity, last_pos, dir);
            return true;
        }

        public bool is_out_of_range(IBoard board, BoardTransform transform, Vector2Int dir, Axis axis=Axis.XY)
        {
            Vector2Int target = transform.move_strategy.calculate_pos(board, transform.pos, dir);
            return board.is_out_of_range(target, axis);
        }

        public IEntity check_dir(IBoard board, BoardTransform transform, Vector2Int dir)
        {
            Vector2Int target = transform.move_strategy.calculate_pos(board, transform.pos, dir);
            return board.get_entity(target);
        }
    }
}