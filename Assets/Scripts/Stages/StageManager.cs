using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public interface IStageManager
{
    public event Action on_stage_ended;
    public void start_stage();
    public bool is_running { get; }
    public Team turn_on_team { get; }
    public int remain_placements { get; set; }
}


public class StageManager : IStageManager
{
    [SerializeField]
    private BoardView board_view;
    public event Action on_stage_ended;
    public bool is_running { get; private set; } = false;
    public Team turn_on_team { get; private set; } = Team.WHITE;
    public int _remain_placements = 1;

    public void start_stage()
    {
        Locator.event_manager.register<EndTurnEvent>(end_turn);
        Locator.card_manager.init_deck(Locator.deck);
        Locator.card_manager.draw(3);
    }

    public void start_turn()
    {
        remain_placements = 1;
        Locator.event_manager.notify(new StartTurnEvent());

        if (turn_on_team == Team.WHITE)
            Locator.card_manager.draw(1);
        Locator.enemy.update();
    }

    public async void end_turn(IEventParam param)
    {
        is_running = true;

        Locator.board.update();
        await Locator.action_manager.run();
        if (Locator.enemy.is_depleted) {
            end_stage();
            return;
        }
            
        turn_on_team = turn_on_team.get_opponent();

        start_turn();

        is_running = false;
    }

    public void end_stage()
    {
        on_stage_ended?.Invoke();
    }
    
    public int remain_placements {
        get { return _remain_placements; }
        set { _remain_placements = Mathf.Max(0, value); }
    }
}
