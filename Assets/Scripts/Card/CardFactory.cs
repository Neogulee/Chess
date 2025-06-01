using System;
using System.Collections.Generic;
using System.Linq;
using Board;
using Board.PieceEffect;
using UnityEngine;


[Serializable]
public class CardData
{
    public PieceInfo info;
    // [SerializeReference]
    // public List<IPieceEffect> effects;
    public List<PieceEffectInfo> effects;
    public CardData(PieceInfo info, List<PieceEffectInfo> effects)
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
