using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class CardData
{
    public PieceInfo info;
    public List<string> effects;
}

public class CardFactory
{
    public PieceCard create(CardData data)
    {
        List<IPieceEffect> effects = new();
        foreach (var effect_name in data.effects)
        {
            Type type = Type.GetType(effect_name + "Effect");
            if (type is null || !typeof(IPieceEffect).IsAssignableFrom(type))
                throw new Exception($"Effect '{effect_name}' not found.");

            effects.Add((IPieceEffect)Activator.CreateInstance(type));
        }
        return new PieceCard(data.info, effects);
    }
}
