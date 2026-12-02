using System.Collections.Generic;
using UnityEngine;


namespace Board
{
    // What happens when a sideways move would leave the board.
    public enum WallMode
    {
        BOUNCE,     // the piece reflects and keeps its new direction
        STRAIGHT,   // the sideways part is dropped: the piece goes straight
    }

    // How pieces advance at the end of their turn.
    public enum MovementMode
    {
        PATTERN,    // each piece follows its own move pattern (knight jumps, bishop goes diagonally)
        LANE,       // every piece advances straight in its lane; patterns only decide what it can capture
    }

    // What happens to the attacker when it destroys the piece it runs into.
    public enum CollisionMode
    {
        ATTACKER_WINS,  // the attacker takes the square
        TRADE,          // both pieces are destroyed: a piece in the way always stops an attacker
    }

    // Variable rules of the board, so that rule variants can be compared in simulations.
    public class BoardRules
    {
        public WallMode wall = WallMode.BOUNCE;
        public MovementMode movement = MovementMode.PATTERN;
        // How many ranks from the own back rank pieces can be placed on.
        public int placement_ranks = 1;
        public CollisionMode collision = CollisionMode.ATTACKER_WINS;
        // Pieces do not move at the end of the turn they were placed, so they can hold a square.
        public bool fresh_pieces_wait = false;

        public static BoardRules standard => new();

        public BoardRules clone()
        {
            return (BoardRules)MemberwiseClone();
        }

        public override string ToString()
        {
            string name = movement == MovementMode.LANE ? "lane" : wall == WallMode.BOUNCE ? "bounce" : "straight";
            if (collision == CollisionMode.TRADE)
                name += "-trade";
            if (fresh_pieces_wait)
                name += "-wait";
            return placement_ranks > 1 ? $"{name}-zone{placement_ranks}" : name;
        }

        // Squares (relative, before applying the team direction) a piece captures on in LANE mode.
        // Explicit captures win; otherwise the sideways steps of its pattern, mirrored to both sides.
        public static List<Vector2Int> get_lane_captures(PieceInfo info)
        {
            List<Vector2Int> captures = new();
            IEnumerable<Vector2Int> source = info.captures != null && info.captures.Count > 0 ? info.captures : info.moves;
            foreach (Vector2Int step in source)
            {
                if (step.x == 0)
                    continue;
                Vector2Int right = new(Mathf.Abs(step.x), step.y), left = new(-Mathf.Abs(step.x), step.y);
                if (!captures.Contains(left))
                    captures.Add(left);
                if (!captures.Contains(right))
                    captures.Add(right);
            }
            return captures;
        }

        // Squares a piece advances in LANE mode: one per step of its pattern.
        public static int get_lane_speed(PieceInfo info)
        {
            return Mathf.Max(1, info.moves?.Count ?? 1);
        }
    }
}
