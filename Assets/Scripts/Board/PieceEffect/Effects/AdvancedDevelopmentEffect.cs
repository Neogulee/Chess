using System.Collections.Generic;
using UnityEngine;


namespace Board.PieceEffect
{
    public class AdvancedDevelopmentEffect : PieceEffect, IPrePlacementHandler
    {
        public void on_pre_placement(IBoard board, Team team, ref List<Vector2Int> positions)
        {
            int rank = board.get_back_rank(team) + board.get_dir(team);
            for (int x = 0; x < board.width; x++)
                positions.Add(new(x, rank));
        }
    }
}
