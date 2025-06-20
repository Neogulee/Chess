using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Board;
using DG.Tweening;
using UnityEngine;


public class DirectionDrawer
{
    private PieceSystem piece_system;
    private Dictionary<Team, (Color, Vector2)> arrows_info = new() {
        {Team.WHITE, (new Color(1.0f, 0.9f, 0.4f, 0.85f), new Vector2(0.1f, 0.0f))},
        {Team.BLACK, (new Color(1.0f, 0.8f, 0.3f, 0.85f), new Vector2(-0.1f, 0.0f))}
    };
    private List<GameObject> arrows = new();

    public DirectionDrawer(PieceSystem piece_system)
    {
        this.piece_system = piece_system;
    }

    public void start_turn(IBoard board)
    {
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

            Vector2Int start = transform.pos;
            Vector2Int current = start;

            Vector2 from = board_view.get_world_pos(start);
            foreach (Vector2Int move in piece.info.moves)
            {
                var next = piece_system.get_next_move(board, entity, move);
                if (board.is_out_of_range(current + next))
                    break;
                current += next;
            }
            Vector2 to = board_view.get_world_pos(current);
            var (color, offset) = arrows_info[piece.team];
            arrows.Add(Locator.arrow_drawer.draw(from, to, color, offset));
        }
    }

    private void erase_next_moves()
    {
        foreach (GameObject arrow in arrows)
            GameObject.Destroy(arrow);

        arrows.Clear();
    }
}