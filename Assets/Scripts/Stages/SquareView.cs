using System;
using System.Collections.Generic;
using UnityEngine;



public class SquareView : MonoBehaviour
{
    public event Action on_mouse_down;
    
    void OnMouseDown()
    {
        on_mouse_down?.Invoke();
    }
}
