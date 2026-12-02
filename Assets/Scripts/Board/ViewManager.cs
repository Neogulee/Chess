using UnityEngine;


namespace Board
{
    public class ViewManager : MonoBehaviour
    {
        [SerializeField]
        private BoardView board_view;
        [SerializeField]
        private PieceObjectFactory piece_object_factory;
        private DirectionDrawer direction_drawer;
        private IBoard board;

        void Awake()
        {
            ViewLocator.view_manager = this;
        }

        public void init(ISystemManager system_manager, IBoard board)
        {
            ViewLocator.init();
            this.board = board;
            ViewLocator.view_manager = this;
            ViewLocator.object_manager.init(system_manager.get_system<EntitySystem>());
            ViewLocator.board_view = board_view;
            ViewLocator.piece_object_factory = piece_object_factory;
            board_view.init(board.width, board.height);
            direction_drawer = new(system_manager.get_system<PieceSystem>());

            system_manager.piece_factory.on_piece_created += on_piece_created;
            system_manager.on_turn_started += update_view;
            system_manager.on_turn_ended += on_turn_ended;
        }

        public void update_view()
        {
            direction_drawer.update(board);
        }

        private void on_piece_created(IEntity entity)
        {
            piece_object_factory.create(entity);
        }

        private void on_turn_ended()
        {
            direction_drawer.end_turn();
        }
    }
}
