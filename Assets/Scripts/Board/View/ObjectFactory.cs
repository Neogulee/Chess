using System.Collections.Generic;
using Board.PieceEffect;
using UnityEngine;



namespace Board
{
    public class ObjectFactory
    {
        public GameObject create(GameObject prefab, IEntity entity)
        {
            BoardTransform transform = entity.transform;
            BoardView board_view = ViewLocator.board_view;
            ObjectManager object_manager = ViewLocator.object_manager;

            GameObject game_object = Object.Instantiate(prefab, board_view.transform);
            game_object.transform.localPosition = board_view.get_local_pos(transform.pos);
            game_object.transform.localScale = new Vector3(board_view.square_width, board_view.square_height);

            object_manager.add(entity, game_object);
            return game_object;
        }
    }
}
