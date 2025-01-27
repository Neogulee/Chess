using System.Collections.Generic;
using UnityEngine;


public class StageManager : MonoBehaviour
{
    void Awake()
    {
        Invoke("init", 0.02f);
    }
    
    public void init()
    {
        Locator.card_manager.init_deck(Locator.deck);
        Locator.card_manager.draw();
        Locator.card_manager.draw();
        Locator.card_manager.draw();
    }
}
