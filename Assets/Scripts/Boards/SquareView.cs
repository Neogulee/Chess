using System;
using System.Collections.Generic;
using UnityEngine;



public class SquareView : MonoBehaviour
{
    public event Action mouse_down;
    
    void OnMouseDown()
    {
        mouse_down?.Invoke();
    }
}
