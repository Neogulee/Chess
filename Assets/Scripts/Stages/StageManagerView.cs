using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class StageManagerView : MonoBehaviour
{
    [SerializeField]
    private BoardView board_view;
    private Dictionary<Team, (Color, Vector2)> arrows_info = new() {
        {Team.WHITE, (new Color(1.0f, 0.9f, 0.4f), new Vector2(0.1f, 0.0f))},
        {Team.BLACK, (new Color(1.0f, 0.8f, 0.3f), new Vector2(-0.1f, 0.0f))}
    };
    private List<GameObject> arrows = new();
    private IStageManager stage_manager = new StageManager();

    void Awake()
    {
        Locator.stage_manager = stage_manager;
        Invoke("start_stage", 0.02f);

        IEventManager event_manager = Locator.event_manager;
        event_manager.register<StartTurnEvent>(on_stage_started);
        event_manager.register<EndTurnEvent>(on_stage_ended);
    }

    void OnDestroy()
    {
        Locator.stage_manager = null;
    }

    private void start_stage()
    {
        stage_manager.start_stage();
    }

    private void on_stage_started(IEventParam param)
    {
        draw_next_moves();
    }

    private void on_stage_ended(IEventParam param)
    {
        erase_next_moves();
    }

    private void draw_next_moves()
    {
        IBoard board = board_view.board;
        foreach (IBoardTransform transform in board.transforms)
        {
            if (transform.get_component<Piece>() is IPiece piece) {
                Vector2Int start = piece.board_transform.pos;
                Vector2Int current = start;

                Vector2 from = board_view.get_world_pos(start);
                foreach (Vector2Int move in piece.info.moves)
                {
                    current += piece.get_next_pos(move);
                    if (board.is_out_of_range(current))
                        break;

                    Vector2 to = board_view.get_world_pos(current);
                    var (color, offset) = arrows_info[piece.team];
                    arrows.Add(Locator.arrow_drawer.draw(from, to, color, offset));
                }
            }
        }
    }

    private void erase_next_moves()
    {
        foreach (GameObject arrow in arrows)
            Destroy(arrow);

        arrows.Clear();
    }
}
