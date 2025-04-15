using System.Collections.Generic;
using UnityEngine;


public class DontDestoryOnLoaded : MonoBehaviour
{
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
}