using System.Collections.Generic;
using System.Linq;
using Board;
using UnityEngine;


// Chooses the card and square by simulating the rest of the turn and the opponent's moves
// for every legal placement, then playing the best one.
public class AIPlayer : PlayerController
{
    private const int MAX_PLACEMENTS_PER_TURN = 16;
    // Skip placing only if every placement is clearly worse than doing nothing.
    private const float PASS_MARGIN = 1.0f;
    // Randomizes the choice between equally good placements.
    private const float TIE_BREAK_NOISE = 0.01f;

    private readonly IStageRuleManager rule_manager;
    private readonly IPlacementEvaluator evaluator;

    private readonly struct Placement
    {
        public readonly PieceCard card;
        public readonly Vector2Int pos;
        public readonly float score;

        public Placement(PieceCard card, Vector2Int pos, float score)
        {
            this.card = card;
            this.pos = pos;
            this.score = score;
        }
    }

    public AIPlayer(
        IPlayer player,
        ICardManager card_manager,
        ISystemManager system_manager,
        SpellFactory spell_factory,
        IEventManager events,
        IStageRuleManager rule_manager,
        IPlacementEvaluator evaluator = null)
            : base(player, card_manager, system_manager, spell_factory, events)
    {
        this.rule_manager = rule_manager;
        this.evaluator = evaluator ?? new PlacementEvaluator();
    }

    public override void update(IStageState stage_state, ITurnState turn_state)
    {
        base.update(stage_state, turn_state);

        for (int i = 0; i < MAX_PLACEMENTS_PER_TURN && turn_state.can_act(player.team); i++)
        {
            // Same card flow as before: one card is drawn for every placement.
            // Cards that could not be placed stay in hand and remain candidates later.
            card_manager.draw();

            if (find_best_placement() is not Placement placement)
                break;

            turn_state.remain_placements--;
            place_piece(stage_state.board, placement.pos, placement.card);
        }

        events.notify(new EndTurnRequestedEvent(player.team));
    }

    private Placement? find_best_placement()
    {
        Placement? best = null;
        foreach (PieceCard card in card_manager.hand.OfType<PieceCard>().ToList())
        {
            foreach (Vector2Int pos in get_placable_pos(stage_state.board, card))
            {
                float score = simulate(card, pos) + (float)Locator.random.NextDouble() * TIE_BREAK_NOISE;
                if (best is null || score > best.Value.score)
                    best = new Placement(card, pos, score);
            }
        }

        if (best is Placement placement && placement.score < simulate(null, default) - PASS_MARGIN)
            return null;
        return best;
    }

    // Plays the placement (or no placement if card is null), the end of this turn
    // and the opponent's moves, then scores the outcome.
    private float simulate(PieceCard card, Vector2Int pos)
    {
        Team opponent = player.team.get_opponent();
        StageSimulation simulation = new(stage_state, rule_manager.get_rules());
        if (card is not null)
            simulation.place(card, pos, player.team);

        simulation.resolve_turn(player.team);
        simulation.resolve_turn(opponent);
        return evaluator.evaluate(stage_state, simulation, player.team);
    }
}
