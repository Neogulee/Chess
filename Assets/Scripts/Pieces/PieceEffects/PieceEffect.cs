using System;
using UnityEngine;


public interface IPieceEffect
{
    public void remove_effect();
    public IPieceEffect clone();
}


[Serializable]
public abstract class PieceEffect : IPieceEffect
{
    protected IPiece piece;

    public virtual void apply_effect(IPiece piece)
    {
        this.piece = piece;
        piece.add_effect(this);
    }

    public virtual void remove_effect()
    {
        
    }

    public IPieceEffect clone()
    {
        var new_effect = (PieceEffect)MemberwiseClone();
        new_effect.piece = null;
        return new_effect;
    }
}