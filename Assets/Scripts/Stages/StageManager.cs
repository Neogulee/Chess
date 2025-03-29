using System.Collections.Generic;
using UnityEngine;


public class StageManager : MonoBehaviour
{
    void Awake()
    {
        Invoke("init", 0.02f);
        Locator.event_manager.register<EndTurnEvent>(end_turn);
    }
    
    public void init()
    {
        Locator.card_manager.init_deck(Locator.deck);
        draw();
    }

    public void end_turn(IEventParam param)
    {
        Locator.board.update();
        Locator.action_manager.run();
    }

    public void draw()
    {
        Locator.card_manager.draw(1);
        Invoke("draw", 0.5f);
    }
}
