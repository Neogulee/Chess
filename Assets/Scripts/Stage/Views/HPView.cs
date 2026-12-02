using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


// Shows a player's HP as a row of hearts and a "hp / max" label on the HUD canvas.
public class HPView : MonoBehaviour
{
    [SerializeField]
    private Sprite heart_sprite = null;
    [SerializeField]
    private RectTransform icon_root = null;
    [SerializeField]
    private TextMeshProUGUI label = null;
    [SerializeField]
    private float icon_size = 30.0f, spacing = 6.0f;
    [SerializeField]
    private Color empty_color = new(1.0f, 1.0f, 1.0f, 0.12f);

    private IPlayer player;
    private Color filled_color;
    private readonly List<Image> icons = new();

    public void configure(RectTransform icon_root, TextMeshProUGUI label, float icon_size, float spacing)
    {
        this.icon_root = icon_root;
        this.label = label;
        this.icon_size = icon_size;
        this.spacing = spacing;
    }

    public void init(IPlayer player)
    {
        if (this.player is not null)
            this.player.on_hp_changed -= on_hp_changed;

        this.player = player;
        filled_color = TeamPalette.of(player.team);
        player.on_hp_changed += on_hp_changed;
        create_icons();
        update_hp(player.hp);
    }

    void OnDestroy()
    {
        if (player is not null)
            player.on_hp_changed -= on_hp_changed;
    }

    private void create_icons()
    {
        RectTransform root = icon_root != null ? icon_root : transform as RectTransform;
        if (root == null)
        {
            Debug.LogWarning($"{name}: HPView needs a RectTransform on the HUD canvas.", this);
            return;
        }
        // Shrink the hearts when there are more than fit in the row.
        float size = icon_size;
        if (player.max_hp > 0 && root.rect.width > 0)
            size = Mathf.Min(icon_size, (root.rect.width + spacing) / player.max_hp - spacing);
        foreach (Image icon in icons)
            if (icon != null)
                Destroy(icon.gameObject);
        icons.Clear();

        for (int i = 0; i < player.max_hp; i++)
        {
            GameObject icon = new("Heart " + i, typeof(RectTransform), typeof(Image));
            RectTransform rect = (RectTransform)icon.transform;
            rect.SetParent(root, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.0f, 0.5f);
            rect.pivot = new Vector2(0.0f, 0.5f);
            rect.sizeDelta = new Vector2(size, size);
            rect.anchoredPosition = new Vector2(i * (size + spacing), 0.0f);

            Image image = icon.GetComponent<Image>();
            image.sprite = heart_sprite != null ? heart_sprite : get_heart_sprite();
            image.preserveAspect = true;
            image.raycastTarget = false;
            icons.Add(image);
        }
    }

    private const int HEART_TEXTURE_SIZE = 64;
    private static Sprite generated_heart = null;

    // A white heart, so it can be tinted with the team color. Drawn from (x^2 + y^2 - 1)^3 - x^2 y^3 <= 0.
    private static Sprite get_heart_sprite()
    {
        if (generated_heart != null)
            return generated_heart;

        const int SAMPLES = 4;
        Texture2D texture = new(HEART_TEXTURE_SIZE, HEART_TEXTURE_SIZE, TextureFormat.RGBA32, false) {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
        };
        Color32[] pixels = new Color32[HEART_TEXTURE_SIZE * HEART_TEXTURE_SIZE];
        for (int py = 0; py < HEART_TEXTURE_SIZE; py++)
        {
            for (int px = 0; px < HEART_TEXTURE_SIZE; px++)
            {
                int inside = 0;
                for (int sy = 0; sy < SAMPLES; sy++)
                {
                    for (int sx = 0; sx < SAMPLES; sx++)
                    {
                        float x = ((px + (sx + 0.5f) / SAMPLES) / HEART_TEXTURE_SIZE - 0.5f) * 2.5f;
                        float y = ((py + (sy + 0.5f) / SAMPLES) / HEART_TEXTURE_SIZE - 0.44f) * 2.5f;
                        float a = x * x + y * y - 1.0f;
                        if (a * a * a - x * x * y * y * y <= 0.0f)
                            inside++;
                    }
                }
                byte alpha = (byte)(255 * inside / (SAMPLES * SAMPLES));
                pixels[py * HEART_TEXTURE_SIZE + px] = new Color32(255, 255, 255, alpha);
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply();

        generated_heart = Sprite.Create(
            texture,
            new Rect(0, 0, HEART_TEXTURE_SIZE, HEART_TEXTURE_SIZE),
            new Vector2(0.5f, 0.5f),
            HEART_TEXTURE_SIZE
        );
        return generated_heart;
    }

    private void on_hp_changed()
    {
        int hp = player.hp;
        StageLocator.action_manager.enqueue(
            () => update_hp(hp)
        );
    }

    private Task update_hp(int hp)
    {
        for (int i = 0; i < icons.Count; i++)
            if (icons[i] != null)
                icons[i].color = i < hp ? filled_color : empty_color;
        if (label != null)
            label.text = $"{Mathf.Max(hp, 0)} / {player.max_hp}";
        return Task.CompletedTask;
    }
}
