using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public interface ILevelManager
{
    public List<EnemyInfo> enemies { get; }
    public int current_stage { get; }
    public void start_stage();
}


public class LevelManager : MonoBehaviour, ILevelManager
{
    [field: SerializeField]
    public List<EnemyInfo> enemies { get; private set; } = new();
    public int current_stage { get; private set; } = 0;

    void Awake()
    {
        Locator.level_manager = this;
        Invoke("init", 0.02f);
    }

    private void init()
    {
        Locator.player = new Player();
        Locator.player.on_hp_depleted += lose_game;
    }

    public async void start_stage()
    {
        await Locator.fade_manager.load_scene_async(SceneName.BATTLE);
        Enemy enemy = new Enemy(enemies[current_stage]);
        Locator.stage_manager.on_stage_ended += on_stage_ended;
    }

    public void lose_game()
    {

    }

    public void win_game()
    {
        
    }

    private void on_stage_ended()
    {
        Locator.enemy = null;
        current_stage++;
        if (current_stage >= enemies.Count)
            win_game();
        else {
            Locator.inventory.balance += 50 * (current_stage + 1);
            Locator.fade_manager.load_scene(SceneName.SHOP);
        }
    }
}
