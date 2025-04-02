using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.VFX;


public class PieceView : MonoBehaviour
{
    [SerializeField]
    private VisualEffect destroy_vfx = null;
    private Piece piece = null;
    private SpriteRenderer sprite_renderer = null;

    void Awake()
    {
        sprite_renderer = GetComponent<SpriteRenderer>();
    }

    public void init(Piece piece)
    {
        this.piece = piece;
        sprite_renderer.sprite = piece.team == Team.WHITE ? piece.info.white_sprite : piece.info.black_sprite;
        piece.board_transform.destroyed += on_destroyed;
    }

    private void on_destroyed()
    {
        Locator.action_manager.enqueue(() => {
            Locator.vfx_factory.create(destroy_vfx);
            return Task.CompletedTask;
        });
    }
}
