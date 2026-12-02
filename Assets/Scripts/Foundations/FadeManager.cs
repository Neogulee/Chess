using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public interface IFadeManager
{
    // Completes once the new scene is loaded (the fade-in continues afterwards).
    // Calling it while a load is in progress returns the in-progress load.
    public Task load_scene_async(string scene_name);
    public void load_scene(string scene_name);
}


public class FadeManager : MonoBehaviour, IFadeManager
{
    [SerializeField]
    private float duration = 0.5f;
    private Image fader;
    private Task loading_task = Task.CompletedTask;
    private Task fade_in_task = Task.CompletedTask;
    private string loading_scene_name = null;

    void Awake()
    {
        fader = GetComponent<Image>();
        fader.enabled = false;
        Locator.fade_manager = this;
    }

    public Task load_scene_async(string scene_name)
    {
        if (!loading_task.IsCompleted) {
            if (loading_scene_name != scene_name)
                Debug.LogWarning($"Ignored loading '{scene_name}' while '{loading_scene_name}' is loading.");
            return loading_task;
        }

        loading_scene_name = scene_name;
        loading_task = load_scene_internal(scene_name);
        return loading_task;
    }

    public void load_scene(string scene_name)
    {
        _ = load_scene_async(scene_name);
    }

    private async Task load_scene_internal(string scene_name)
    {
        await fade_in_task;

        fader.enabled = true;
        await fade(true);
        await SceneManager.LoadSceneAsync(scene_name);
        fade_in_task = fade_in();
    }

    private async Task fade(bool is_fade_out)
    {
        float time = 0.0f;
        while (time < duration)
        {
            time = Mathf.Min(time + Time.deltaTime, duration);

            Color temp = fader.color;
            temp.a = duration > 0.0f ? time / duration : 1.0f;
            if (!is_fade_out)
                temp.a = 1.0f - temp.a;
            fader.color = temp;

            await Task.Yield();
        }
    }

    private async Task fade_in()
    {
        await fade(false);
        fader.enabled = false;
    }
}
