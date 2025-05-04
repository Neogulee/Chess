using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.VFX;


public class PieceView : MonoBehaviour
{
    [SerializeField]
    private VisualEffect destroy_vfx = null;
    private Piece piece = null;
    private SpriteRenderer sprite_renderer = null;
    private TextMeshPro effect_icons;
    private BoardTransformView board_transform_view = null;

    void Awake()
    {
        sprite_renderer = GetComponent<SpriteRenderer>();
        effect_icons = transform.Find("Effects").GetComponent<TextMeshPro>();
        board_transform_view = GetComponent<BoardTransformView>();
    }

    public void init(Piece piece)
    {
        this.piece = piece;
        sprite_renderer.sprite = piece.team == Team.WHITE ? piece.info.white_sprite : piece.info.black_sprite;
        board_transform_view.on_object_destroyed += on_object_destroyed;
        piece.on_effect_updated += on_effect_updated;
        piece.on_pre_attack += on_pre_attack;
        piece.on_post_attack += on_post_attack;
    }

    private void on_effect_updated()
    {
        effect_icons.text = Locator.piece_effect_icon_manager.get_icon_string(piece.effects);
    }

    private void on_object_destroyed()
    {
        FactoryLocator.vfx_factory.create(destroy_vfx);
    }

    private void on_pre_attack(IPiece target)
    {
        // Locator.action_manager.begin_batch_enqueue();
    }

    private void on_post_attack()
    {
        // Locator.action_manager.end_batch_enqueue();
    }
}
