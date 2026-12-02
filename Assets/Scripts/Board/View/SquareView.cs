using System;
using UnityEngine;


public class SquareView : MonoBehaviour
{
    public event Action mouse_down, mouse_entered, mouse_exited;

    void OnMouseDown()
    {
        if (!PointerGuard.is_over_ui())
            mouse_down?.Invoke();
    }

    void OnMouseEnter()
    {
        mouse_entered?.Invoke();
    }

    void OnMouseExit()
    {
        mouse_exited?.Invoke();
    }
}
