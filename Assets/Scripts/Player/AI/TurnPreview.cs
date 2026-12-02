using System.Collections.Generic;
using System.Linq;
using Board;
using UnityEngine;


public readonly struct PieceForecast
{
    public readonly IEntity entity;
    public readonly Team team;
    public readonly Vector2Int from, to;
    public readonly bool destroyed;

    public PieceForecast(IEntity entity, Team team, Vector2Int from, Vector2Int to, bool destroyed)
    {
        this.entity = entity;
        this.team = team;
        this.from = from;
        this.to = to;
        this.destroyed = destroyed;
    }
}


// What will happen if `team` ends its turn now and the opponent then ends its turn without placing anything.
// Runs the real rules in a StageSimulation, so unlike single-piece predictions it includes the move order
// (pieces in front move first) and chain reactions. Used for the arrows on the board.
public static class TurnPreview
{
    public static List<PieceForecast> forecast(IStageState stage_state, IEnumerable<IStageRule> rules, Team team)
    {
        StageSimulation simulation = new(stage_state, rules);
        PieceSystem pieces = simulation.system_manager.get_system<PieceSystem>();
        IBoard board = simulation.stage_state.board;
        List<PieceForecast> result = new();

        var sources = stage_state.board.get_entities<Piece>()
                .Where(e => !e.get_component<Piece>().is_destroyed)
                .Select(e => (source: e, copy: simulation.copy_of(e), piece: e.get_component<Piece>()))
                .Where(x => x.copy is not null)
                .ToList();

        foreach (Team mover in new[] { team, team.get_opponent() })
        {
            var moving = sources
                    .Where(x => x.piece.team == mover && !x.copy.get_component<Piece>().is_destroyed)
                    .Select(x => (x.source, x.copy, from: x.copy.transform.pos, aim: pieces.predict_destination(board, x.copy)))
                    .ToList();

            simulation.resolve_turn(mover);

            foreach (var m in moving)
            {
                bool destroyed = m.copy.get_component<Piece>().is_destroyed;
                // A destroyed piece is drawn up to where it was heading (the collision or the goal).
                Vector2Int to = destroyed ? m.aim : m.copy.transform.pos;
                result.Add(new PieceForecast(m.source, mover, m.from, to, destroyed));
            }
        }
        return result;
    }
}
