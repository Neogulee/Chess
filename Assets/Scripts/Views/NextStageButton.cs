using UnityEngine;

public class NextStageButton : MonoBehaviour
{
    public void load_next_stage()
    {
        Locator.level_manager.start_stage();
    }
}
