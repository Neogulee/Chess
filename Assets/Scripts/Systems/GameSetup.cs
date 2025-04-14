using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class CardData
{
    public PieceInfo info;
    public List<string> effects;
}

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
        foreach (CardData data in deck)
        {
            List<IPieceEffect> effects = new();
            foreach (var effect_name in data.effects)
            {
                Type type = Type.GetType(effect_name + "Effect");
                if (type is not null && typeof(IPieceEffect).IsAssignableFrom(type))
                    effects.Add((IPieceEffect)Activator.CreateInstance(type));
            }
            Locator.deck.add_card(new PieceCard(data.info, effects));
        }
    }
}
