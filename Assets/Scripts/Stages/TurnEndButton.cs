using UnityEngine;


public class TurnEndButton : MonoBehaviour
{
    void OnMouseDown()
    {
        Locator.event_manager.notify(new EndTurnEvent());
    }
}
