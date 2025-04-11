using System.Collections.Generic;
using UnityEngine;


public class GameSetup : MonoBehaviour
{
    public List<PieceInfo> deck;
    void Awake()
    {
        Invoke("init", 0.01f);
    }

    public void init()
    {
        foreach (PieceInfo info in deck)
            Locator.deck.add_card(new PieceCard(info, new List<IPieceEffect>() { new ShieldEffect() }));
    }
}
