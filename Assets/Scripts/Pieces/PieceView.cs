using UnityEngine;


public class PieceView : MonoBehaviour
{
    IPiece piece = null;
    SpriteRenderer sprite_renderer = null;
    void Awake()
    {
        sprite_renderer = GetComponent<SpriteRenderer>();
    }

    public void init(IPiece piece)
    {
        this.piece = piece;
        sprite_renderer.sprite = piece.info.white_sprite;
    }
}
