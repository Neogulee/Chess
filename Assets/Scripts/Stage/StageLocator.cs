using UnityEngine.SceneManagement;


public static class StageLocator
{
    public static IEventManager event_manager = null;
    public static IActionManager action_manager = null;
    public static StageUIManager stage_ui_manager = null;

    static StageLocator()
    {
        SceneManager.sceneUnloaded += on_scene_unloaded;
        init();
    }

    public static void init()
    {
        event_manager = new EventManager();
        action_manager = new ActionManager();
        stage_ui_manager = null;
    }

    private static void on_scene_unloaded(Scene scene)
    {
        init();
    }
}