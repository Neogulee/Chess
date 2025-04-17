using System;
using System.Collections.Generic;
using UnityEngine;


public class GameSetup : MonoBehaviour
{
    [SerializeField]
    public List<CardData> deck;
    void Awake()
    {
        Invoke("init", 0.01f);
    }

    public void init()
    {
        CardFactory card_factory = FactoryLocator.card_factory;
        foreach (CardData data in deck)
            Locator.deck.add_card(card_factory.create(data));
    }
}
