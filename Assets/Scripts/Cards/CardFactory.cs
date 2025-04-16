using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


[Serializable]
public class CardData
{
    public PieceInfo info;
    [SerializeReference]
    public List<IPieceEffect> effects;
}


public class CardFactory
{
    public PieceCard create(CardData data)
    {
        return new PieceCard(data.info, data.effects);
    }
}
