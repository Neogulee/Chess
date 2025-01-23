using System.Collections.Generic;
using UnityEngine;


public class PieceFactory : MonoBehaviour
{
    GameObject prefab = null;
    public void create(IBoard board, PieceInfo piece_info, Vector2Int pos, List<PieceEffect> effects)
    {
        GameObject piece_object = Instantiate(prefab);
        IPiece piece = piece_object.GetComponent<Piece>();
        piece.init(piece_info);
        piece_object.GetComponent<BoardTransform>().init(board);

        foreach (PieceEffect effect in effects)
            piece.apply_effect(effect);    
    }
}
