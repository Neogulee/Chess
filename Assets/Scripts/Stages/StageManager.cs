using System.Collections.Generic;
using UnityEngine;


public interface IStageManager
{
    public bool is_running { get; }
    public Team turn_on_team { get; }
}

public class StageManager : MonoBehaviour, IStageManager
{
    public bool is_running { get; private set; } = false;
    public Team turn_on_team { get; private set; } = Team.WHITE;
    void Awake()
    {
        Invoke("init", 0.02f);
        Locator.event_manager.register<EndTurnEvent>(end_turn);
        Locator.stage_manager = this;
    }
    
    public void init()
    {
        Locator.card_manager.init_deck(Locator.deck);
        Locator.card_manager.draw(5);
    }

    public void start_turn()
    {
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
        turn_on_team = (Team)((int)turn_on_team ^ 1);

        start_turn();

        is_running = false;
    }
}
