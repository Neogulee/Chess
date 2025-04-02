using System.Collections.Generic;
using UnityEngine;


public class EnemyTester : MonoBehaviour
{
    public EnemyInfo info;
    void Awake()
    {
        Locator.enemy = new Enemy(info);
        Invoke("init", 0.01f);
    }

    public void init()
    {
    }
}
