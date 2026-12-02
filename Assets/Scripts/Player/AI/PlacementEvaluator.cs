using System.Linq;
using Board;
using UnityEngine;


public interface IPlacementEvaluator
{
    // Scores a simulated future from the point of view of `team`. Higher is better.
    public float evaluate(IStageState before, StageSimulation after, Team team);
}


// Heuristic: HP difference first, then material, advancement and imminent goals.
public class PlacementEvaluator : IPlacementEvaluator
{
    private const float DECISIVE = 100000.0f;

    public float hp_weight = 10.0f;
    public float piece_weight = 2.0f;
    public float advance_weight = 1.0f;
    // Our pieces about to score will move before the opponent can react: almost certain damage.
    public float own_goal_threat_weight = 8.0f;
    // Opponent pieces about to score can still be blocked or destroyed on our next turn.
    public float opponent_goal_threat_weight = 5.0f;

    public float evaluate(IStageState before, StageSimulation after, Team team)
    {
        Team opponent = team.get_opponent();
        IStageState state = after.stage_state;

        if (state.get_player(team).is_depleted)
            return -DECISIVE;
        if (state.get_player(opponent).is_depleted)
            return DECISIVE;

        float score = hp_weight * (hp_lost(before, state, opponent) - hp_lost(before, state, team));

        IBoard board = state.board;
        PieceSystem piece_system = after.system_manager.get_system<PieceSystem>();
        foreach (IEntity entity in board.get_entities<Piece>())
        {
            Piece piece = entity.get_component<Piece>();
            bool is_mine = piece.team == team;
            float sign = is_mine ? 1.0f : -1.0f;

            score += sign * piece_weight * get_piece_value(piece);
            score += sign * advance_weight * get_advancement(board, entity, piece);

            Vector2Int destination = piece_system.predict_destination(board, entity);
            if (board.is_back_rank(piece.team.get_opponent(), destination.y))
                score += sign * (is_mine ? own_goal_threat_weight : opponent_goal_threat_weight) * get_goal_damage(piece);
        }
        return score;
    }

    private static int hp_lost(IStageState before, IStageState after, Team team)
    {
        return before.get_player(team).hp - after.get_player(team).hp;
    }

    private static float get_piece_value(Piece piece)
    {
        int effect_value = piece.effects.Sum(effect => effect.info.value);
        return Mathf.Max(0.25f, 1.0f + 0.2f * effect_value);
    }

    // 0 on the own back rank, 1 on the opponent's back rank.
    private static float get_advancement(IBoard board, IEntity entity, Piece piece)
    {
        int distance = Mathf.Abs(entity.transform.pos.y - board.get_back_rank(piece.team));
        return (float)distance / (board.height - 1);
    }

    private static int get_goal_damage(Piece piece)
    {
        return 1 + piece.effects.Count(effect => effect is IReachedHandler);
    }
}
