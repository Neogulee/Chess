using Board;
using UnityEngine;


public class EndTurnButton : MonoBehaviour
{
    [SerializeField]
    private Team team;
    private bool is_enabled = true;
    private object enabled_lock = new();

    void Awake()
    {
        StageLocator.event_manager.register<StartTurnEvent>(on_started_turn);
    }

    void OnMouseDown()
    {
        lock (enabled_lock) {
            if (!is_enabled)
                return;
            is_enabled = false;
        }
        StageLocator.event_manager.notify(new EndTurnEvent());
    }

    private void on_started_turn(StartTurnEvent param)
    {
        if (param.turn_state.turn_on_team == team)
            lock (enabled_lock) { is_enabled = true; }
    }
}
