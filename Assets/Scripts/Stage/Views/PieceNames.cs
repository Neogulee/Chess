using System.Collections.Generic;
using System.Linq;
using Board;
using UnityEngine;


// Display names and movement descriptions of pieces.
public static class PieceNames
{
    private static readonly Dictionary<string, string> KOREAN = new() {
        { "Pawn", "폰" },
        { "Rook", "룩" },
        { "Bishop", "비숍" },
        { "Knight", "나이트" },
        { "King", "킹" },
        { "Queen", "퀸" },
    };

    public static string of(PieceInfo info)
    {
        if (info == null)
            return "";
        return KOREAN.TryGetValue(info.name, out string name) ? name : info.piece_name;
    }

    public static string describe_moves(PieceInfo info)
    {
        if (info == null || info.moves == null || info.moves.Count == 0)
            return "움직이지 않음";

        Vector2Int first = info.moves[0];
        if (info.moves.All(move => move == first))
            return describe_step(first, info.moves.Count);
        return string.Join(", ", info.moves.Select(move => describe_step(move, 1)));
    }

    public static bool can_bounce(PieceInfo info)
    {
        return info != null && info.moves != null && info.moves.Any(move => move.x != 0);
    }

    private static string describe_step(Vector2Int step, int repeat)
    {
        int x = Mathf.Abs(step.x), y = Mathf.Abs(step.y);
        if (x == 0)
            return $"앞으로 {y * repeat}칸";
        if (y == 0)
            return $"옆으로 {x * repeat}칸";
        if (x == y)
            return $"대각선으로 {x * repeat}칸";
        return $"옆으로 {x}칸, 앞으로 {y}칸 점프" + (repeat > 1 ? $" x{repeat}" : "");
    }
}
