using UnityEngine;


public interface IInventory
{
    public int balance { get; set; }
}


public class Inventory : IInventory
{
    public int balance { get; set; } = 200;
}