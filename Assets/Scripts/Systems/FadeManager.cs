using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public interface IFadeManager
{
    public Task load_scene_async(string scene_name);
    public void load_scene(string scene_name);

}

public class FadeManager : MonoBehaviour, IFadeManager
{
    [SerializeField]
    private float duration = 0.5f;
    private Image fader;
    private bool is_loading = false;

    void Awake()
    {
        fader = GetComponent<Image>();
        fader.enabled = false;
        Locator.fade_manager = this;
    }

    public async Task load_scene_async(string scene_name)
    {
        if (is_loading)
            return;
        
        is_loading = true;
        fader.enabled = true;
        await fade();
        await SceneManager.LoadSceneAsync(scene_name);
        _ = fade_in();
    }
    
    public void load_scene(string scene_name)
    {
        _ = load_scene_async(scene_name);
    }

    private async Task fade(bool is_fade_out=true)
    {
        float time = 0.0f;
        while (time < duration)
        {
            time = Mathf.Min(time + Time.deltaTime, duration);

            Color temp = fader.color;
            temp.a = time / duration;
            if (!is_fade_out)
                temp.a = 1.0f - temp.a;
            fader.color = temp;

            await Task.Yield();
        }
        await Task.CompletedTask;
    }

    private async Task fade_in()
    {
        await fade(false);
        is_loading = false;
        fader.enabled = false;
    }
}
