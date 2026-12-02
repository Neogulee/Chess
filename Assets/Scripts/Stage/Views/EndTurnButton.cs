using Board;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


// Ends the team's turn from a UI button, the Space key, or a click on a world-space collider.
public class EndTurnButton : MonoBehaviour
{
    [SerializeField]
    private Team team = Team.WHITE;
    [SerializeField]
    private Key shortcut = Key.Space;
    [SerializeField]
    private Button button = null;

    private bool is_enabled = false;

    void Awake()
    {
        StageLocator.event_manager.register<StartTurnEvent>(on_turn_started);
        StageLocator.event_manager.register<EndTurnEvent>(on_turn_ended);
        set_enabled(false);
    }

    public void configure(Button button)
    {
        this.button = button;
        button.onClick.AddListener(request);
        set_enabled(is_enabled);
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (shortcut != Key.None && keyboard != null && keyboard[shortcut].wasPressedThisFrame)
            request();
    }

    // Kept for the old world-space button, which has a collider instead of a UI Button.
    void OnMouseDown()
    {
        if (PointerGuard.is_over_ui())
            return;
        request();
    }

    // Also bound to the UI button's onClick.
    public void request()
    {
        if (!is_enabled)
            return;

        set_enabled(false);
        StageLocator.event_manager.notify(new EndTurnRequestedEvent(team));
    }

    private void set_enabled(bool enabled)
    {
        is_enabled = enabled;
        if (button != null)
            button.interactable = enabled;
    }

    private void on_turn_started(StartTurnEvent param)
    {
        set_enabled(param.turn_state.turn_on_team == team);
    }

    private void on_turn_ended(EndTurnEvent param)
    {
        set_enabled(false);
    }
}
