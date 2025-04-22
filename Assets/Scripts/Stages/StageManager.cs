using System;
using System.Collections.Generic;
using UnityEngine;


public interface IStageManager
{
    public event Action on_stage_ended;
    public bool is_running { get; }
    public Team turn_on_team { get; }
    public int remain_placements { get; set; }
}


public class StageManager : MonoBehaviour, IStageManager
{
    public event Action on_stage_ended;
    public bool is_running { get; private set; } = false;
    public Team turn_on_team { get; private set; } = Team.WHITE;
    public int _remain_placements = 1;
    void Awake()
    {
        Invoke("init", 0.02f);
        Locator.event_manager.register<EndTurnEvent>(end_turn);
        Locator.stage_manager = this;
    }

    void OnDestroy()
    {
        Locator.stage_manager = null;
    }
    
    public void init()
    {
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
            
        turn_on_team = (Team)((int)turn_on_team ^ 1);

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
