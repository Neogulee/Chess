using System;
using System.Collections.Generic;
using System.Linq;
using Board;
using UnityEngine;

namespace ChessSim
{
    public struct Decision
    {
        public Choice? choice;
        public int option_count;
        public float score_range;
        public bool forced_damage;  // every option (and passing) loses HP by the end of the opponent's next turn
    }

    public interface IPolicy
    {
        Decision choose(Match match, Team team);
    }

    // Plays a random legal placement.
    public class RandomPolicy : IPolicy
    {
        private readonly System.Random random;
        public RandomPolicy(System.Random random) { this.random = random; }

        public Decision choose(Match match, Team team)
        {
            List<Choice> options = match.choices(team).ToList();
            return new Decision {
                choice = options.Count == 0 ? null : options[random.Next(options.Count)],
                option_count = options.Count,
            };
        }
    }

    // The game's AI: simulates each placement through the end of this turn and the opponent's turn.
    public class LookaheadPolicy : IPolicy
    {
        private const float PASS_MARGIN = 1.0f;
        private readonly System.Random random;
        private readonly PlacementEvaluator evaluator = new();
        private readonly float noise;

        public LookaheadPolicy(System.Random random, float noise = 0.01f)
        {
            this.random = random;
            this.noise = noise;
        }

        public Decision choose(Match match, Team team)
        {
            List<Choice> options = match.choices(team).ToList();
            (float pass_score, int pass_loss) = simulate(match, team, null);

            Choice? best = null;
            float best_score = float.MinValue, min_score = pass_score, max_score = pass_score;
            int min_loss = pass_loss;
            foreach (Choice option in options)
            {
                (float score, int loss) = simulate(match, team, option);
                min_score = Mathf.Min(min_score, score);
                max_score = Mathf.Max(max_score, score);
                min_loss = Math.Min(min_loss, loss);
                score += (float)random.NextDouble() * noise;
                if (score > best_score) { best_score = score; best = option; }
            }

            if (best is not null && best_score < pass_score - PASS_MARGIN)
                best = null;

            return new Decision {
                choice = best,
                option_count = options.Count + 1,
                score_range = max_score - min_score,
                forced_damage = min_loss > 0,
            };
        }

        private (float score, int hp_loss) simulate(Match match, Team team, Choice? choice)
        {
            StageSimulation simulation = new(match.stage_state, match.rule_manager.get_rules());
            if (choice is Choice c)
                simulation.place(c.card, c.pos, team);
            simulation.resolve_turn(team);
            simulation.resolve_turn(team.get_opponent());
            int loss = match.player(team).hp - simulation.stage_state.get_player(team).hp;
            return (evaluator.evaluate(match.stage_state, simulation, team), loss);
        }
    }
}
