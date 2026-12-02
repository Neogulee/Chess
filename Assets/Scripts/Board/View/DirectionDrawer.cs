using System.Collections.Generic;
using Board;
using UnityEngine;


public class DirectionDrawer
{
    private readonly PieceSystem piece_system;
    private readonly Dictionary<Team, (Color, Vector2)> arrows_info = new() {
        {Team.WHITE, (TeamPalette.with_alpha(TeamPalette.player, 0.9f), Vector2.zero)},
        {Team.BLACK, (TeamPalette.with_alpha(TeamPalette.enemy, 0.9f), Vector2.zero)}
    };
    private readonly List<GameObject> arrows = new();

    public DirectionDrawer(PieceSystem piece_system)
    {
        this.piece_system = piece_system;
    }

    public void update(IBoard board)
    {
        erase_next_moves();
        draw_next_moves(board);
    }

    public void end_turn()
    {
        erase_next_moves();
    }

    // Arrows from a full simulation of this turn and the opponent's reply (move order and chains included).
    // Pieces that will be destroyed get a fainter arrow up to where they fall.
    public void update_forecast(IStageState stage_state, IEnumerable<IStageRule> rules, Team turn_team,
            PieceCard candidate = null, Vector2Int candidate_pos = default)
    {
        erase_next_moves();
        BoardView board_view = ViewLocator.board_view;
        foreach (PieceForecast forecast in TurnPreview.forecast(stage_state, rules, turn_team, candidate, candidate_pos))
        {
            if (forecast.from == forecast.to)
                continue;

            var (color, offset) = arrows_info[forecast.team];
            if (forecast.destroyed)
                color.a *= 0.45f;
            Vector2 from = board_view.get_world_pos(forecast.from);
            Vector2 to = board_view.get_world_pos(forecast.to);
            arrows.Add(Locator.arrow_drawer.draw(from, to, color, offset, forecast.team == Team.WHITE ? 0.5f : 0.0f));
        }
    }

    private void draw_next_moves(IBoard board)
    {
        BoardView board_view = ViewLocator.board_view;

        foreach (IEntity entity in board.get_entities())
        {
            Piece piece = entity.get_component<Piece>();
            BoardTransform transform = entity.transform;
            if (piece is null)
                continue;

            Vector2Int destination = piece_system.predict_destination(board, entity);
            if (destination == transform.pos)
                continue;

            Vector2 from = board_view.get_world_pos(transform.pos);
            Vector2 to = board_view.get_world_pos(destination);
            var (color, offset) = arrows_info[piece.team];
            arrows.Add(Locator.arrow_drawer.draw(from, to, color, offset, piece.team == Team.WHITE ? 0.5f : 0.0f));
        }
    }

    private void erase_next_moves()
    {
        foreach (GameObject arrow in arrows)
            GameObject.Destroy(arrow);

        arrows.Clear();
    }
}