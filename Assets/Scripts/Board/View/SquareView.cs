using System;
using System.Collections.Generic;
using UnityEngine;


public class SquareView : MonoBehaviour
{
    public event Action mouse_down, mouse_entered, mouse_exited;

    void OnMouseDown()
    {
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
