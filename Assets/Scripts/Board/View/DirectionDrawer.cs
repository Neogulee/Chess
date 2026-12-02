using System.Collections.Generic;
using Board;
using UnityEngine;


public class DirectionDrawer
{
    private readonly PieceSystem piece_system;
    private readonly Dictionary<Team, (Color, Vector2)> arrows_info = new() {
        {Team.WHITE, (new Color(1.0f, 0.9f, 0.4f, 0.85f), new Vector2(0.0f, 0.0f))},
        {Team.BLACK, (new Color(1.0f, 0.8f, 0.3f, 0.85f), new Vector2(0.0f, 0.0f))}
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