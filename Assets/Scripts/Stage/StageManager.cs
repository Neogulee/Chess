using System;
using System.Collections.Generic;
using System.Linq;
using Board;
using UnityEngine;


public interface IStageManager
{
    public event Action<Team> on_stage_ended;
    public void start_stage();
    public bool is_running { get; }
}


public class StageManager : IStageManager
{
    public event Action<Team> on_stage_ended;
    public bool is_running { get; private set; } = false;

    private ISystemManager system_manager;
    private IStageState stage_state;
    private ITurnState turn_state;
    private Dictionary<Team, IPlayerController> controllers;
    private Team turn_on_team = Team.WHITE;
    private CardSelectionManager card_selection_manager = new();

    public StageManager(ISystemManager system_manager, IStageState stage_state, Dictionary<Team, IPlayerController> controllers)
    {
        this.system_manager = system_manager;
        this.stage_state = stage_state;
        this.controllers = controllers;
        StageLocator.event_manager.register<EndTurnEvent>(end_turn);
    }

    public void start_stage()
    {
        start_turn();
    }

    public void start_turn()
    {
        turn_state = new TurnState(
            turn_on_team,
            1
        );
        system_manager.start_turn(stage_state, turn_state);
        StageLocator.event_manager.notify(new StartTurnEvent(turn_state));
        controllers[turn_on_team].update(stage_state, turn_state);
    }

    public async void end_turn(EndTurnEvent param)
    {
        is_running = true;

        system_manager.end_turn(stage_state, turn_state);
        await StageLocator.action_manager.run();

        foreach (var (team, _) in controllers)
        {
            if (stage_state.get_player(team).is_depleted) { 
                on_stage_ended?.Invoke(team);
                return;
            }
        }
            
        turn_on_team = turn_on_team.get_opponent();

        is_running = false;
        
        start_turn();
    }
}
