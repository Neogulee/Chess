using System.Collections.Generic;
using UnityEngine;


public class AdvancedDevelopmentEffect : PieceEffect, IPrePlacementHandler
{
    public int priority { get; private set; } = 0;

    public List<Vector2Int> handle_pre_placement(List<Vector2Int> positions, Team team)
    {
        IBoard board = Locator.board;

        int rank = board.get_back_rank(team) + board.get_dir(team);
        for (int x = 0; x < board.width; x++)
            positions.Add(new(x, rank));
        return positions;
    }
}
