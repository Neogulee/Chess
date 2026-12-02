using Board;
using Board.PieceEffect;
using TMPro;
using UnityEngine;


// Draws a piece as a board-game token: a team-colored ring, a light disc and the piece art on top.
public class PieceView : MonoBehaviour
{
    private const int DISC_TEXTURE_SIZE = 128;
    private static Sprite disc_sprite = null;

    // Sizes in world units; a board square is about 0.93 units wide.
    [SerializeField]
    private float ring_scale = 0.74f;
    [SerializeField]
    private float disc_scale = 0.67f;
    [SerializeField]
    private float art_scale = 0.6f;
    [SerializeField]
    private Vector2 effect_offset = new(0.3f, 0.3f);

    private Piece piece = null;
    private SpriteRenderer art_renderer, ring_renderer, disc_renderer;
    private TextMeshPro effect_icons;

    void Awake()
    {
        SpriteRenderer root_renderer = GetComponent<SpriteRenderer>();
        effect_icons = transform.Find("Effects").GetComponent<TextMeshPro>();

        int layer = root_renderer.sortingLayerID;
        int order = root_renderer.sortingOrder;
        ring_renderer = create_layer("Ring", get_disc_sprite(), ring_scale, layer, order + 1);
        disc_renderer = create_layer("Disc", get_disc_sprite(), disc_scale, layer, order + 2);
        art_renderer = create_layer("Art", null, art_scale, layer, order + 3);
        effect_icons.sortingLayerID = layer;
        effect_icons.sortingOrder = order + 4;
        effect_icons.transform.localPosition = effect_offset;

        // The root renderer only provides the sorting settings now.
        root_renderer.enabled = false;
    }

    public void init(Piece piece)
    {
        this.piece = piece;
        art_renderer.sprite = piece.team == Team.WHITE ? piece.info.white_sprite : piece.info.black_sprite;
        ring_renderer.color = TeamPalette.of(piece.team);
        disc_renderer.color = TeamPalette.token_of(piece.team);
        on_effect_updated();
    }

    // Pieces turn around when they bounce off a wall or are flipped by a spell.
    void LateUpdate()
    {
        if (piece != null)
            art_renderer.flipX = piece.is_flipped;
    }

    public void on_effect_updated()
    {
        effect_icons.text = PieceEffectIconManager.get_icon_string(piece.effects);
    }

    private SpriteRenderer create_layer(string name, Sprite sprite, float scale, int sorting_layer, int sorting_order)
    {
        GameObject layer = new(name);
        layer.transform.SetParent(transform, false);
        layer.transform.localScale = new Vector3(scale, scale, 1.0f);

        SpriteRenderer layer_renderer = layer.AddComponent<SpriteRenderer>();
        layer_renderer.sprite = sprite;
        layer_renderer.sortingLayerID = sorting_layer;
        layer_renderer.sortingOrder = sorting_order;
        return layer_renderer;
    }

    // A white anti-aliased circle, one unit wide, tinted per layer.
    private static Sprite get_disc_sprite()
    {
        if (disc_sprite != null)
            return disc_sprite;

        Texture2D texture = new(DISC_TEXTURE_SIZE, DISC_TEXTURE_SIZE, TextureFormat.RGBA32, false) {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
        };
        Color32[] pixels = new Color32[DISC_TEXTURE_SIZE * DISC_TEXTURE_SIZE];
        float radius = DISC_TEXTURE_SIZE / 2.0f;
        Vector2 center = new(radius, radius);
        for (int y = 0; y < DISC_TEXTURE_SIZE; y++)
        {
            for (int x = 0; x < DISC_TEXTURE_SIZE; x++)
            {
                float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center);
                byte alpha = (byte)(Mathf.Clamp01(radius - distance) * 255);
                pixels[y * DISC_TEXTURE_SIZE + x] = new Color32(255, 255, 255, alpha);
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply();

        disc_sprite = Sprite.Create(
            texture,
            new Rect(0, 0, DISC_TEXTURE_SIZE, DISC_TEXTURE_SIZE),
            new Vector2(0.5f, 0.5f),
            DISC_TEXTURE_SIZE
        );
        return disc_sprite;
    }
}
