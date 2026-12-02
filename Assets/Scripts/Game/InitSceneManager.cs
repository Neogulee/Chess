using UnityEngine;


public class InitSceneManager : MonoBehaviour
{
    public enum InitialScene
    {
        BATTLE,
        SHOP,
    };

    public InitialScene initial_scene;

    // Start runs after every Awake of this scene, so all locators are already registered.
    void Start()
    {
        switch (initial_scene)
        {
            case InitialScene.BATTLE:
                Locator.level_manager.start_stage();
                break;
            case InitialScene.SHOP:
                Locator.fade_manager.load_scene(SceneName.SHOP);
                break;
        }
    }
}
