using System;
using UnityEngine;


public interface IPlayer
{
    public event Action on_hp_changed, on_hp_depleted;
    public int max_hp { get; }
    public int hp { get; }
    public bool is_depleted { get; }
    public void take_damage(int amount);
    public void heal(int amount);
}


public class Player : IPlayer
{
    public event Action on_hp_changed, on_hp_depleted;
    public int max_hp { get; private set; } = 3;
    public int hp { get; private set; } = 3;
    public bool is_depleted { get; private set; } = false;
    
    public void take_damage(int amount)
    {
        if (is_depleted)
            return;
            
        hp = Mathf.Max(0, hp - amount);
        on_hp_changed?.Invoke();
        if (hp <= 0) {
            on_hp_depleted?.Invoke();
            is_depleted = true;
        }
    }

    public void heal(int amount)
    {
        if (is_depleted)
            return;

        hp = Mathf.Min(max_hp, hp + amount);
        on_hp_changed?.Invoke();
    }
}
