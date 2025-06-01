using UnityEngine;


public class DontDestoryOnLoaded : MonoBehaviour
{
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
}