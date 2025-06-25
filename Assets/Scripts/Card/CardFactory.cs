using System;
using System.Collections.Generic;
using System.Linq;
using Board;
using Board.PieceEffect;
using UnityEngine;


public interface ICardData { }


[Serializable]
public class PieceCardData : ICardData
{
    public PieceInfo info;
    public List<PieceEffectInfo> effects;
    public PieceCardData(PieceInfo info, List<PieceEffectInfo> effects)
    {
        this.info = info;
        this.effects = effects;
    }
}


[Serializable]
public class SpellCardData : ICardData
{
    public SpellInfo info;
    public SpellCardData(SpellInfo info)
    {
        this.info = info;
    }
}


public class CardFactory
{
    public Card create(ICardData data)
    {
        if (data is PieceCardData piece_data)
            return new PieceCard(piece_data.info, piece_data.effects);
        else if (data is SpellCardData spell_data)
            return new SpellCard(spell_data.info);
        return null;
    }
}
