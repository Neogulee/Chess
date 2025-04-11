using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;


public class PieceCard : Card
{
    public PieceInfo piece_info;
    public List<IPieceEffect> piece_effects { get; } = new();
    
    public PieceCard(PieceInfo piece_info)
    {
        this.piece_info = piece_info;
    }
    
    public PieceCard(PieceInfo piece_info, List<IPieceEffect> piece_effects)
    {
        this.piece_info = piece_info;
        this.piece_effects = new(piece_effects);
    }
}
