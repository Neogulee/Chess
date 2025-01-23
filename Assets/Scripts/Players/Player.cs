using UnityEngine;


public interface IPlayer
{
    public int max_hp { get; }
    public int hp { get; }
}

public class Player : IPlayer
{
    public int max_hp { get; private set; } = 5;
    public int hp { get; private set; } = 5;
}
