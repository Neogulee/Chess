using System.Linq;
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
        private IStageState stage_state = null;
        private IStageRuleManager rule_manager = null;
        private Team turn_team = Team.WHITE;
        private bool is_resolving = false;
        private PlacementSystem placement_system;
        // The selected piece card and the square under the cursor: their placement is previewed.
        private PieceCard selected_card = null;
        private Vector2Int? hovered = null;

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
            placement_system = system_manager.get_system<PlacementSystem>();

            system_manager.piece_factory.on_piece_created += on_piece_created;
            system_manager.on_turn_started += update_view;
            system_manager.on_turn_ended += on_turn_ended;
        }

        // With a stage state the arrows show a full simulation of the turn instead of single-piece predictions.
        public void set_forecast_source(IStageState stage_state, IStageRuleManager rule_manager)
        {
            this.stage_state = stage_state;
            this.rule_manager = rule_manager;
            StageLocator.event_manager.register<StartTurnEvent>(on_start_turn);
            StageLocator.event_manager.register<CardSelectedEvent>(on_card_selected);
            StageLocator.event_manager.register<SquareMouseEnteredEvent>(on_square_entered);
            StageLocator.event_manager.register<SquareMouseExitedEvent>(on_square_exited);
        }

        public void update_view()
        {
            if (is_resolving)
                return;
            if (stage_state is not null && rule_manager is not null)
            {
                if (get_candidate() is Vector2Int pos)
                    direction_drawer.update_forecast(stage_state, rule_manager.get_rules(), turn_team, selected_card, pos);
                else
                    direction_drawer.update_forecast(stage_state, rule_manager.get_rules(), turn_team);
            }
            else
                direction_drawer.update(board);
        }

        // The hovered square, if the selected card could be placed there now.
        private Vector2Int? get_candidate()
        {
            if (selected_card is null || !hovered.HasValue || turn_team != Team.WHITE)
                return null;
            Vector2Int pos = hovered.Value;
            var placable = placement_system.get_placable_pos(board, turn_team, selected_card.piece_effects);
            if (!placable.Contains(pos))
                return null;
            return pos;
        }

        private void on_card_selected(CardSelectedEvent param)
        {
            selected_card = param.card as PieceCard;
            update_view();
        }

        private void on_square_entered(SquareMouseEnteredEvent param)
        {
            hovered = param.pos;
            if (selected_card is not null)
                update_view();
        }

        private void on_square_exited(SquareMouseExitedEvent param)
        {
            hovered = null;
            if (selected_card is not null)
                update_view();
        }

        private void on_start_turn(StartTurnEvent param)
        {
            turn_team = param.turn_state.turn_on_team;
            is_resolving = false;
            update_view();
        }

        private void on_piece_created(IEntity entity)
        {
            piece_object_factory.create(entity);
            // The placed card leaves the hand; CardSelectedEvent may not follow.
            selected_card = null;
            update_view();
        }

        private void on_turn_ended()
        {
            is_resolving = stage_state is not null;
            direction_drawer.end_turn();
        }
    }
}
