using System;
using System.Collections.Generic;
using Board;
using UnityEngine;


public interface IStageManager
{
    // Raised with the losing team.
    public event Action<Team> on_stage_ended;
    public void start_stage();
    public bool is_resolving { get; }
}


public class StageManager : IStageManager
{
    private static readonly Team[] TEAMS_BY_LOSING_PRIORITY = { Team.WHITE, Team.BLACK };

    public event Action<Team> on_stage_ended;
    public bool is_resolving => turn_state?.phase == TurnPhase.RESOLVING;

    private readonly ISystemManager system_manager;
    private readonly IStageState stage_state;
    private readonly IEventManager events;
    private readonly IActionManager action_manager;
    private readonly Dictionary<Team, IPlayerController> controllers;
    private readonly CardSelectionManager card_selection_manager;
    private ITurnState turn_state;
    private Team turn_on_team = Team.WHITE;
    private bool is_ended = false;

    public StageManager(
            ISystemManager system_manager,
            IStageState stage_state,
            Dictionary<Team, IPlayerController> controllers,
            IEventManager events,
            IActionManager action_manager)
    {
        this.system_manager = system_manager;
        this.stage_state = stage_state;
        this.controllers = controllers;
        this.events = events;
        this.action_manager = action_manager;
        card_selection_manager = new(events);
        events.register<EndTurnRequestedEvent>(on_end_turn_requested);
    }

    public void start_stage()
    {
        start_turn();
    }

    private void start_turn()
    {
        turn_state = new TurnState(turn_on_team, 1);
        system_manager.start_turn(stage_state, turn_state);
        events.notify(new StartTurnEvent(turn_state));
        controllers[turn_on_team].update(stage_state, turn_state);
    }

    private void on_end_turn_requested(EndTurnRequestedEvent param)
    {
        if (is_ended || turn_state is null
                || turn_state.phase != TurnPhase.ACTION
                || param.team != turn_state.turn_on_team)
            return;

        end_turn();
    }

    private async void end_turn()
    {
        try
        {
            turn_state.phase = TurnPhase.RESOLVING;
            events.notify(new EndTurnEvent(turn_state));
            system_manager.end_turn(stage_state, turn_state);
            await action_manager.run();

            if (find_loser() is Team loser) {
                is_ended = true;
                on_stage_ended?.Invoke(loser);
                return;
            }

            turn_on_team = turn_on_team.get_opponent();
            start_turn();
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
    }

    // If both players are out of HP at once, the human (WHITE) loses.
    private Team? find_loser()
    {
        foreach (Team team in TEAMS_BY_LOSING_PRIORITY)
            if (stage_state.get_player(team)?.is_depleted == true)
                return team;
        return null;
    }
}
