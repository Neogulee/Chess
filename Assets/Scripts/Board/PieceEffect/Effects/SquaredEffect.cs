using System.Collections.Generic;
using UnityEngine;


namespace Board.PieceEffect
{
    public abstract class SquaredEffect : PieceEffect, IPrePlacementHandler
    {
        // Filters run after the effects that add positions (e.g. AdvancedDevelopmentEffect).
        public int priority => PieceHandlerPriority.FILTER_PLACEMENT;

        public void on_pre_placement(IBoard board, Team team, ref List<Vector2Int> positions)
        {
            List<Vector2Int> ret = new();
            foreach (var pos in positions)
                if (check_pos(pos))
                    ret.Add(pos);
            positions = ret;
        }

        protected abstract bool check_pos(Vector2Int pos);
    }


    public class LightSquaredEffect : SquaredEffect
    {
        protected override bool check_pos(Vector2Int pos)
        {
            return (pos.x + pos.y) % 2 != 0;
        }
    }


    public class DarkSquaredEffect : SquaredEffect
    {
        protected override bool check_pos(Vector2Int pos)
        {
            return (pos.x + pos.y) % 2 == 0;
        }
    }
}