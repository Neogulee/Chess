using UnityEngine;


public class EndTurnButton : MonoBehaviour
{
    private bool is_enabled = true;
    private object enabled_lock = new();
    void Awake()
    {
        Locator.event_manager.register<StartTurnEvent>(on_started_turn);
    }

    void OnMouseDown()
    {
        lock (enabled_lock) {
            if (!is_enabled)
                return;
            is_enabled = false;
        }
        Locator.event_manager.notify(new EndTurnEvent());
    }

    private void on_started_turn(IEventParam param)
    {
        if (Locator.stage_manager.turn_on_team == Team.WHITE)
            lock (enabled_lock) { is_enabled = true; }
    }
}
