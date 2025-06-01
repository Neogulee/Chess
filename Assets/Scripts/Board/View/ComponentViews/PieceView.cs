using System.Threading.Tasks;
using Board;
using Board.PieceEffect;
using TMPro;
using UnityEngine;
using UnityEngine.VFX;


public class PieceView : MonoBehaviour
{
    private Piece piece = null;
    private SpriteRenderer sprite_renderer = null;
    private TextMeshPro effect_icons;

    void Awake()
    {
        sprite_renderer = GetComponent<SpriteRenderer>();
        effect_icons = transform.Find("Effects").GetComponent<TextMeshPro>();
    }

    public void init(Piece piece)
    {
        this.piece = piece;
        sprite_renderer.sprite = piece.team == Team.WHITE ? piece.info.white_sprite : piece.info.black_sprite;
        on_effect_updated();
    }

    public void on_effect_updated()
    {
        effect_icons.text = PieceEffectIconManager.get_icon_string(piece.effects);
    }
}
