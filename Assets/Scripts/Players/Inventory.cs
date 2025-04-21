using System;
using UnityEngine;


public interface IInventory
{
    public event Action on_balance_changed;
    public int balance { get; set; }
}


public class Inventory : IInventory
{
    public event Action on_balance_changed;
    
    private int _balance = 200;
    public int balance {
        get { return _balance; }
        set {
            _balance = value;
            on_balance_changed?.Invoke();
        }
    }
}