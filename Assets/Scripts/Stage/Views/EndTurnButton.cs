using Board;
using UnityEngine;


public class EndTurnButton : MonoBehaviour
{
    [SerializeField]
    private Team team;
    private bool is_enabled = false;

    void Awake()
    {
        StageLocator.event_manager.register<StartTurnEvent>(on_turn_started);
        StageLocator.event_manager.register<EndTurnEvent>(on_turn_ended);
    }

    void OnMouseDown()
    {
        if (!is_enabled || PointerGuard.is_over_ui())
            return;

        is_enabled = false;
        StageLocator.event_manager.notify(new EndTurnRequestedEvent(team));
    }

    private void on_turn_started(StartTurnEvent param)
    {
        is_enabled = param.turn_state.turn_on_team == team;
    }

    private void on_turn_ended(EndTurnEvent param)
    {
        is_enabled = false;
    }
}
