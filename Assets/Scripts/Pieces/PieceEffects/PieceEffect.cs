using System;
using UnityEngine;


public interface IPieceEffect
{
    public void remove_effect();
}

public abstract class PieceEffect : IPieceEffect
{
    protected IPiece piece;
    public virtual void apply_effect(IPiece piece)
    {
        this.piece = piece;
        piece.add_effect(this);
    }
    public abstract void remove_effect();
}