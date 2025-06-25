using System;
using System.Collections.Generic;
using UnityEngine;


public class GameSetup : MonoBehaviour
{
    [SerializeField]
    public List<PieceCardData> deck;
    [SerializeField]
    public List<SpellCardData> spell_deck;
    void Awake()
    {
        Invoke("init", 0.02f);
    }

    public void init()
    {
        CardFactory card_factory = FactoryLocator.card_factory;
        foreach (PieceCardData data in deck)
            Locator.deck.add_card(card_factory.create(data));
        foreach (SpellCardData data in spell_deck)
            Locator.deck.add_card(card_factory.create(data));
    }
}
