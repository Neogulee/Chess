using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;


public class PieceCard : Card
{
    public event Action on_effects_updated;
    public PieceInfo piece_info;
    public List<IPieceEffect> piece_effects { get; } = new();
    
    public PieceCard(PieceInfo piece_info)
    {
        this.piece_info = piece_info;
    }

    public PieceCard(PieceInfo piece_info, List<IPieceEffect> piece_effects)
    {
        this.piece_info = piece_info;
        this.piece_effects = piece_effects.Select(x => x.clone()).ToList();
    }

    public override Card clone()
    {
        return new PieceCard(piece_info, piece_effects);
    }

    public void add_effect(IPieceEffect effect)
    {
        piece_effects.Add(effect);
        on_effects_updated?.Invoke();
    }

    public void remove_effect(IPieceEffect effect)
    {
        piece_effects.Remove(effect);
        on_effects_updated?.Invoke();
    }

    public HandlerManager<T> get_handlers<T>() where T : IHandler
    {
        return new HandlerManager<T>(piece_effects.OfType<T>());
    }
}
