using System;
using System.Collections.Generic;
using System.Linq;
using Board;
using Board.PieceEffect;
using Unity.VisualScripting;


public class PieceCard : Card
{
    public event Action on_effects_updated;
    public PieceInfo piece_info;
    public List<PieceEffectInfo> piece_effects { get; } = new();
    
    public PieceCard(PieceInfo piece_info)
    {
        this.piece_info = piece_info;
    }

    public PieceCard(PieceInfo piece_info, List<PieceEffectInfo> piece_effects)
    {
        this.piece_info = piece_info;
        this.piece_effects = new(piece_effects);
    }

    public override Card clone()
    {
        return new PieceCard(piece_info, piece_effects);
    }

    public void add_effect(PieceEffectInfo effect)
    {
        piece_effects.Add(effect);
        on_effects_updated?.Invoke();
    }

    public void remove_effect(PieceEffectInfo effect)
    {
        piece_effects.Remove(effect);
        on_effects_updated?.Invoke();
    }
}
