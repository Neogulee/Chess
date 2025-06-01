using System;
using UnityEngine;


public interface IPlayer
{
    public event Action on_hp_changed, on_hp_depleted;
    public Board.Team team { get; }
    public int max_hp { get; }
    public int hp { get; }
    public bool is_depleted { get; }
    public void take_damage(int amount);
    public void heal(int amount);
}


public class Player : IPlayer
{
    public event Action on_hp_changed, on_hp_depleted;
    public Board.Team team { get; }
    public int max_hp { get; private set; }
    public int hp { get; private set; }
    public bool is_depleted { get; private set; } = false;

    public Player(Board.Team team, int hp)
    {
        this.team = team;
        max_hp = this.hp = hp;
    }
    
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
