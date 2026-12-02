using UnityEngine;


// The class name must match the file name for Unity to bind the component.
public class DontDestroyOnLoaded : MonoBehaviour
{
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
}
