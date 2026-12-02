using System.Collections.Generic;
using Board;
using UnityEngine;


public class BoardHighlighter : MonoBehaviour
{    
    [SerializeField]
    private BoardView board_view;

    public Team team;
    private PieceCard selected_card = null;
    private bool highlight_enabled = false;
    private IPlayerController player_controller = null;
    private IBoard board = null;
    private ITurnState turn_state = null;

    void Awake()
    {   
        IEventManager event_manager = StageLocator.event_manager;
        event_manager.register<CardSelectedEvent>(on_card_selected);
        event_manager.register<StartTurnEvent>(on_turn_started);
        event_manager.register<EndTurnEvent>(on_turn_ended);
    }

    public void init(IPlayerController player_controller, IBoard board)
    {
        this.player_controller = player_controller;
        this.board = board;
    }

    private void update_highlight_squares()
    {
        if (board_view == null)
            return;

        board_view.unhighlight_squares();
        if (highlight_enabled && player_controller is not null && turn_state is not null
                && turn_state.can_act(team) && selected_card is not null)
            foreach (var pos in player_controller.get_placable_pos(board, selected_card))
                board_view.set_highlight(pos, true);
    }

    private void on_card_selected(CardSelectedEvent param)
    {
        if (param.card is PieceCard piece_card)
            selected_card = piece_card;
        else
            selected_card = null;
            
        update_highlight_squares();
    }

    private void on_turn_started(StartTurnEvent param)
    {
        turn_state = param.turn_state;
        highlight_enabled = turn_state.turn_on_team == team;
        update_highlight_squares();
    }

    private void on_turn_ended(EndTurnEvent param)
    {
        turn_state = null;
        highlight_enabled = false;
        update_highlight_squares();
    }
}
