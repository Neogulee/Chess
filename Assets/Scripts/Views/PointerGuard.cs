using UnityEngine.EventSystems;


public static class PointerGuard
{
    // OnMouseDown & co. ignore UI, so world objects must check this to avoid being clicked through panels.
    public static bool is_over_ui()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}
