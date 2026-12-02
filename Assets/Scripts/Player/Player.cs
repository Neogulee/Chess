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

    public Player(Board.Team team, int max_hp) : this(team, max_hp, max_hp) { }

    public Player(Board.Team team, int max_hp, int hp)
    {
        this.team = team;
        this.max_hp = max_hp;
        this.hp = Mathf.Clamp(hp, 0, max_hp);
        is_depleted = this.hp <= 0;
    }
    
    public void take_damage(int amount)
    {
        if (is_depleted)
            return;
            
        hp = Mathf.Max(0, hp - amount);
        if (hp <= 0)
            is_depleted = true;

        on_hp_changed?.Invoke();
        if (is_depleted)
            on_hp_depleted?.Invoke();
    }

    public void heal(int amount)
    {
        if (is_depleted)
            return;

        hp = Mathf.Min(max_hp, hp + amount);
        on_hp_changed?.Invoke();
    }
}
