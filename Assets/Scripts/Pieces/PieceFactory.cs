using System.Collections.Generic;
using UnityEngine;


public class PieceFactory : MonoBehaviour
{
    [SerializeField]
    private GameObject prefab = null;
    [SerializeField]
    private BoardView board_view = null;
    
    void Awake()
    {
        FactoryLocator.piece_factory = this;
    }

    void OnDestroy()
    {
        FactoryLocator.piece_factory = null;
    }

    public void create(PieceInfo piece_info, Vector2Int pos, Team team, List<IPieceEffect> effects)
    {
        GameObject piece_object = Instantiate(prefab, board_view.transform);
        piece_object.transform.localPosition = board_view.get_local_pos(pos);
        piece_object.transform.localScale = new Vector3(board_view.square_width, board_view.square_height);

        BoardTransform board_transform = new(board_view.board, pos);
        BoardTransformView board_transform_view = piece_object.GetComponent<BoardTransformView>();
        board_transform_view.init(board_transform, board_view);

        Piece piece = new(piece_info, team);
        board_transform.add_component(piece);
        PieceView piece_view = piece_object.GetComponent<PieceView>();
        piece_view.init(piece);
        
        foreach (PieceEffect effect in effects)
            effect.apply_effect(piece);    
    }
}
