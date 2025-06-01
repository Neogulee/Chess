using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class InitSceneManager : MonoBehaviour
{
    public enum InitialScene
    {
        BATTLE,
        SHOP,
    };
    
    public InitialScene initial_scene;

    void Awake()
    {
        Invoke("load_scene", 0.03f);
    }

    private void load_scene()
    {
        switch (initial_scene)
        {
            case InitialScene.BATTLE:
                Locator.level_manager.start_stage();
                break;
            case InitialScene.SHOP:
                SceneManager.LoadScene(SceneName.SHOP);
                break;
        }
    }
}
