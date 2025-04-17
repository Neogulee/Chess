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
    public CardData(PieceInfo info, List<IPieceEffect> effects)
    {
        this.info = info;
        this.effects = effects;
    }
}


public class CardFactory
{
    public PieceCard create(CardData data)
    {
        return new PieceCard(data.info, data.effects);
    }
}
