using System;
using UnityEngine;


public interface IPlayer
{
    public event Action on_hp_changed;
    public int max_hp { get; }
    public int hp { get; }
    public void take_damage(int amount);
    public void heal(int amount);
}

public class Player : IPlayer
{
    public event Action on_hp_changed;
    public int max_hp { get; private set; } = 5;
    public int hp { get; private set; } = 5;
    
    public void take_damage(int amount)
    {
        hp = Mathf.Max(0, hp - amount);
        on_hp_changed?.Invoke();
    }

    public void heal(int amount)
    {
        hp = Mathf.Min(max_hp, hp + amount);
        on_hp_changed?.Invoke();
    }
}
