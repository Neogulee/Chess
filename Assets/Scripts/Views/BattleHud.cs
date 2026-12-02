using Board;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


// Builds the battle screen of the approved mockup (docs/design, 1920x1080 reference) at runtime,
// so the scene file needs no manual editing. Called by LevelManager before the stage is set up:
// it resizes the board, adds the HUD panels, moves the rule and descriptor texts into them,
// hides the old world-space HP and End Turn objects and hands the new views to StageUIManager.
public static class BattleHud
{
    private const string HUD_NAME = "Battle HUD";
    private const string FONT_PATH = "Fonts & Materials/NanumGothic SDF";

    private const float PIXELS_PER_UNIT = 108.0f;  // 1080 px over an orthographic size of 5
    private const float BOARD_CENTER_Y = 412.0f;   // from the top of the screen
    private static float frame_width => GameRules.BOARD_WIDTH * 100.0f + 20.0f;
    private static float frame_height => GameRules.BOARD_HEIGHT * 100.0f + 20.0f;
    private static float frame_top => BOARD_CENTER_Y - frame_height / 2.0f;
    private static float frame_bottom => BOARD_CENTER_Y + frame_height / 2.0f;

    private static readonly Color BACKGROUND = hex(0x1E2326);
    private static readonly Color BOARD_FRAME = hex(0x1A1F22);
    private static readonly Color PANEL = hex(0x252B2F);
    private static readonly Color PANEL_BORDER = hex(0x343C42);
    private static readonly Color PANEL_INSET = hex(0x2C3338);
    private static readonly Color TEXT = hex(0xE8ECEF);
    private static readonly Color MUTED = hex(0xA3AEB6);

    private static TMP_FontAsset font;
    private static Sprite panel_sprite;

    public static void build()
    {
        GameObject canvas_object = GameObject.Find("Canvas");
        StageUIManager ui_manager = StageLocator.stage_ui_manager;
        if (canvas_object == null || ui_manager == null)
        {
            Debug.LogWarning("BattleHud: Canvas or StageUIManager not found; keeping the scene layout.");
            return;
        }
        Transform canvas = canvas_object.transform;
        if (canvas.Find(HUD_NAME) != null)
            return;

        font = Resources.Load<TMP_FontAsset>(FONT_PATH);
        if (font == null)
            Debug.LogWarning($"BattleHud: font '{FONT_PATH}' not found in Resources.");
        if (panel_sprite == null)
            panel_sprite = create_panel_sprite();

        setup_camera();
        setup_board();
        setup_canvas(canvas_object);

        RectTransform hud = rect(HUD_NAME, canvas);
        hud.SetAsFirstSibling();  // behind the hand
        stretch(hud);

        build_board_captions(hud);
        HPView enemy_hp = build_enemy_panel(hud, canvas, out TextMeshProUGUI stage_label, out TextMeshProUGUI enemy_hand);
        BattleLogView log_view = build_log_panel(hud);
        HPView player_hp = build_player_panel(hud);
        TurnView turn_view = build_turn_panel(hud, stage_label, enemy_hand);
        build_inspector(hud, canvas);
        build_end_turn_button(hud);
        setup_hand(canvas);

        ui_manager.attach_hud(player_hp, enemy_hp, turn_view, log_view);

        Transform old_ui = ui_manager.transform;
        deactivate(old_ui.Find("White HP"));
        deactivate(old_ui.Find("Black HP"));
        deactivate(old_ui.Find("End Turn Button"));
        deactivate(canvas.Find("Descriptor"));
    }

    // ---------------------------------------------------------------- world

    private static void setup_camera()
    {
        Camera camera = Camera.main;
        if (camera == null)
            return;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = BACKGROUND;
    }

    private static void setup_board()
    {
        GameObject board = GameObject.Find("Board");
        if (board == null)
            return;

        Vector3 position = board.transform.position;
        board.transform.position = new Vector3(0.0f, (540.0f - BOARD_CENTER_Y) / PIXELS_PER_UNIT, position.z);

        // Must run before ViewManager.init builds the squares.
        BoardView board_view = board.GetComponent<BoardView>();
        if (board_view != null)
        {
            board_view.square_width = 100.0f / PIXELS_PER_UNIT;
            board_view.square_height = 100.0f / PIXELS_PER_UNIT;
        }

        Transform background = board.transform.Find("Background");
        if (background != null)
        {
            background.localScale = new Vector3(frame_width / PIXELS_PER_UNIT, frame_height / PIXELS_PER_UNIT, 1.0f);
            SpriteRenderer frame = background.GetComponent<SpriteRenderer>();
            if (frame != null)
                frame.color = BOARD_FRAME;
        }
    }

    // ---------------------------------------------------------------- canvas

    private static void setup_canvas(GameObject canvas)
    {
        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler == null)
            return;
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 1.0f;
    }

    private static void build_board_captions(RectTransform hud)
    {
        TextMeshProUGUI top = text(hud, "Enemy Side Caption", "적 진영  |  아군 기물이 도달하면 적 HP -1", 0, 0, 520, 30, 18, TeamPalette.enemy);
        place(top.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -(frame_top - 38)), new Vector2(520, 30));
        top.alignment = TextAlignmentOptions.Center;

        TextMeshProUGUI bottom = text(hud, "Player Side Caption", "아군 배치 구역", 0, 0, 200, 30, 18, TeamPalette.player);
        place(bottom.rectTransform, new Vector2(0.5f, 1), new Vector2(-(frame_width / 2 - 100), -(frame_bottom + 10)), new Vector2(200, 30));

        RectTransform legend = rect("Arrow Legend", hud);
        place(legend, new Vector2(0.5f, 1), new Vector2(frame_width / 2 - 100, -(frame_bottom + 10)), new Vector2(200, 30));
        image(legend, "Player Arrow", TeamPalette.player, 40, 12, 24, 6, null);
        text(legend, "Player Label", "아군 이동", 70, 4, 70, 24, 16, MUTED);
        image(legend, "Enemy Arrow", TeamPalette.enemy, 130, 12, 24, 6, null);
        text(legend, "Enemy Label", "적 이동", 160, 4, 60, 24, 16, MUTED);
    }

    private static HPView build_enemy_panel(RectTransform hud, Transform canvas,
            out TextMeshProUGUI stage_label, out TextMeshProUGUI enemy_hand)
    {
        RectTransform panel = panel_left(hud, "Enemy Panel", 52, 332);
        portrait(panel, TeamPalette.enemy, 24, 24, 112);
        stage_label = text(panel, "Stage Label", "적 지휘관  |  스테이지 1", 152, 26, 304, 24, 18, MUTED);
        text(panel, "Name", "[적 지휘관 이름]", 152, 52, 304, 40, 28, TEXT, FontStyles.Bold);
        HPView hp = hp_view(panel, "Enemy HP", 152, 100, 304, 20, 2);

        RectTransform rule_box = inset(panel, "Rule Box", 24, 152, 432, 132);
        text(rule_box, "Rule Title", "스테이지 규칙", 16, 12, 400, 22, 16, MUTED);
        Transform rule_view = canvas.Find("Rule View");
        if (rule_view != null)
        {
            RectTransform rule_rect = (RectTransform)rule_view;
            rule_rect.SetParent(rule_box, false);
            place_top_left(rule_rect, 16, 38, 400, 86);
            restyle(rule_view.GetComponent<TextMeshProUGUI>(), 18, TEXT);
        }

        enemy_hand = text(panel, "Enemy Hand", "적 손패 0장", 24, 296, 432, 24, 18, MUTED);
        return hp;
    }

    private static BattleLogView build_log_panel(RectTransform hud)
    {
        RectTransform panel = panel_left(hud, "Log Panel", 404, 288);
        text(panel, "Title", "전투 기록", 24, 20, 432, 26, 20, TEXT, FontStyles.Bold);
        TextMeshProUGUI log_text = text(panel, "Log", "", 24, 58, 432, 210, 18, TEXT);
        log_text.lineSpacing = 12;
        log_text.overflowMode = TextOverflowModes.Truncate;
        // Awake picks up the text on the same object.
        return log_text.gameObject.AddComponent<BattleLogView>();
    }

    private static HPView build_player_panel(RectTransform hud)
    {
        RectTransform panel = panel_left(hud, "Player Panel", 716, 312);
        portrait(panel, TeamPalette.player, 24, 24, 148);
        text(panel, "Caption", "아군 지휘관", 196, 30, 260, 24, 18, MUTED);
        text(panel, "Name", "[지휘관 이름]", 196, 58, 260, 44, 32, TEXT, FontStyles.Bold);
        HPView hp = hp_view(panel, "Player HP", 196, 120, 260, 30, 6);

        // Placeholder until commander abilities are designed.
        RectTransform ability = inset(panel, "Ability", 24, 196, 432, 92);
        image(ability, "Accent", TeamPalette.player, 0, 0, 6, 92, null);
        text(ability, "Title", "고유 능력  |  [능력 이름]", 24, 18, 392, 30, 22, TEXT, FontStyles.Bold);
        text(ability, "Detail", "스테이지당 1회  (준비 중)", 24, 54, 392, 24, 16, MUTED);
        return hp;
    }

    private static TurnView build_turn_panel(RectTransform hud, TextMeshProUGUI stage_label, TextMeshProUGUI enemy_hand)
    {
        RectTransform panel = panel_right(hud, "Turn Panel", 52, 200);
        Image accent = image(panel, "Accent", TeamPalette.player, 0, 0, 6, 200, null);
        TextMeshProUGUI title = text(panel, "Title", "준비 중", 28, 22, 300, 52, 40, TEXT, FontStyles.Bold);
        TextMeshProUGUI turn = text(panel, "Turn", "턴 1", 328, 30, 128, 32, 24, MUTED);
        turn.alignment = TextAlignmentOptions.TopRight;
        TextMeshProUGUI status = text(panel, "Status", "", 28, 92, 428, 30, 22, TEXT);
        text(panel, "Hint", "카드를 골라 파란 칸에 올려 결과를 보고 배치하세요", 28, 140, 428, 44, 17, MUTED);

        TurnView turn_view = panel.gameObject.AddComponent<TurnView>();
        turn_view.configure(title, turn, status, stage_label, enemy_hand, accent);
        return turn_view;
    }

    private static void build_inspector(RectTransform hud, Transform canvas)
    {
        RectTransform panel = panel_right(hud, "Inspector", 276, 616);
        TextMeshProUGUI caption = text(panel, "Caption", "정보", 24, 22, 270, 24, 18, MUTED);
        TextMeshProUGUI title = text(panel, "Title", "", 24, 50, 270, 84, 30, TEXT, FontStyles.Bold);

        RectTransform grid = rect("Move Grid", panel);
        place_top_left(grid, 306, 22, 150, 120);
        GridLayoutGroup layout = grid.gameObject.AddComponent<GridLayoutGroup>();
        layout.cellSize = new Vector2(27, 27);
        layout.spacing = new Vector2(3, 3);
        layout.childAlignment = TextAnchor.UpperRight;

        Transform descriptor = canvas.Find("Descriptor/Text");
        if (descriptor == null)
        {
            Debug.LogWarning("BattleHud: Canvas/Descriptor/Text not found; the inspector has no DescriptView.");
            return;
        }

        RectTransform body = (RectTransform)descriptor;
        body.SetParent(panel, false);
        place_top_left(body, 24, 160, 432, 432);
        TextMeshProUGUI body_text = descriptor.GetComponent<TextMeshProUGUI>();
        restyle(body_text, 19, TEXT);
        if (body_text != null)
        {
            body_text.lineSpacing = 8;
            body_text.alignment = TextAlignmentOptions.TopLeft;
        }

        DescriptView descript_view = descriptor.GetComponent<DescriptView>();
        if (descript_view != null)
            descript_view.configure(caption, title, grid);
    }

    private static void build_end_turn_button(RectTransform hud)
    {
        RectTransform root = rect("End Turn Button", hud);
        place(root, new Vector2(1, 1), new Vector2(-56, -916), new Vector2(480, 112), new Vector2(1, 1));
        Image background = root.gameObject.AddComponent<Image>();
        background.sprite = panel_sprite;
        background.type = Image.Type.Sliced;
        background.color = Color.white;

        Button button = root.gameObject.AddComponent<Button>();
        button.targetGraphic = background;
        ColorBlock colors = button.colors;
        colors.normalColor = TeamPalette.player;
        colors.highlightedColor = Color.Lerp(TeamPalette.player, Color.white, 0.15f);
        colors.pressedColor = Color.Lerp(TeamPalette.player, Color.black, 0.2f);
        colors.selectedColor = TeamPalette.player;
        colors.disabledColor = hex(0x3A4248);
        colors.colorMultiplier = 1.0f;
        button.colors = colors;

        text(root, "Label", "턴 종료", 32, 20, 300, 48, 36, Color.white, FontStyles.Bold);
        text(root, "Subline", "배치한 기물이 앞줄부터 이동합니다", 32, 70, 340, 24, 17, TeamPalette.with_alpha(Color.white, 0.75f));

        RectTransform key = rect("Key", root);
        place_top_left(key, 372, 36, 80, 40);
        Image key_background = key.gameObject.AddComponent<Image>();
        key_background.sprite = panel_sprite;
        key_background.type = Image.Type.Sliced;
        key_background.color = TeamPalette.with_alpha(Color.white, 0.18f);
        key_background.raycastTarget = false;
        TextMeshProUGUI key_label = text(key, "Label", "Space", 0, 0, 80, 40, 18, Color.white);
        key_label.alignment = TextAlignmentOptions.Center;

        root.gameObject.AddComponent<EndTurnButton>().configure(button);
    }

    private static void setup_hand(Transform canvas)
    {
        Transform card_manager = canvas.Find("Card Manager");
        if (card_manager == null)
            return;

        // Cards are 210x280; at 0.72 they become about 150x200 with their centers 136 px above the bottom edge.
        RectTransform hand = (RectTransform)card_manager;
        hand.anchorMin = hand.anchorMax = new Vector2(0.5f, 0.0f);
        hand.anchoredPosition = new Vector2(0, 136);
        hand.sizeDelta = new Vector2(1160, 300);
        hand.localScale = new Vector3(0.72f, 0.72f, 1.0f);

        GridPositioner positioner = card_manager.GetComponent<GridPositioner>();
        if (positioner != null)
            positioner.spacing = new Vector2(20, 0);
    }

    // ---------------------------------------------------------------- building blocks

    private static RectTransform panel_left(RectTransform hud, string name, float top, float height)
    {
        RectTransform panel = panel_frame(hud, name);
        place(panel, new Vector2(0, 1), new Vector2(56, -top), new Vector2(480, height), new Vector2(0, 1));
        return panel;
    }

    private static RectTransform panel_right(RectTransform hud, string name, float top, float height)
    {
        RectTransform panel = panel_frame(hud, name);
        place(panel, new Vector2(1, 1), new Vector2(-56, -top), new Vector2(480, height), new Vector2(1, 1));
        return panel;
    }

    // A 1 px border image with the panel fill inside; content goes on top of the fill.
    private static RectTransform panel_frame(RectTransform parent, string name)
    {
        RectTransform panel = rect(name, parent);
        Image border = panel.gameObject.AddComponent<Image>();
        border.sprite = panel_sprite;
        border.type = Image.Type.Sliced;
        border.color = PANEL_BORDER;
        border.raycastTarget = false;

        RectTransform fill = rect("Fill", panel);
        stretch(fill, 1);
        Image fill_image = fill.gameObject.AddComponent<Image>();
        fill_image.sprite = panel_sprite;
        fill_image.type = Image.Type.Sliced;
        fill_image.color = PANEL;
        fill_image.raycastTarget = false;
        return panel;
    }

    private static RectTransform inset(RectTransform parent, string name, float x, float y, float w, float h)
    {
        return image(parent, name, PANEL_INSET, x, y, w, h, panel_sprite).rectTransform;
    }

    private static void portrait(RectTransform parent, Color team_color, float x, float y, float size)
    {
        Image frame = image(parent, "Portrait", Color.Lerp(PANEL, team_color, 0.35f), x, y, size, size, panel_sprite);
        TextMeshProUGUI label = text(frame.rectTransform, "Placeholder", "초상화", 0, 0, size, size, 16,
            TeamPalette.with_alpha(TEXT, 0.6f));
        label.alignment = TextAlignmentOptions.Center;
    }

    private static HPView hp_view(RectTransform parent, string name, float x, float y, float w, float icon_size, float spacing)
    {
        RectTransform root = rect(name, parent);
        place_top_left(root, x, y, w, icon_size);
        RectTransform icons = rect("Hearts", root);
        place_top_left(icons, 0, 0, w - 70, icon_size);
        TextMeshProUGUI label = text(root, "Label", "", w - 70, 0, 70, icon_size, Mathf.Clamp(icon_size * 0.8f, 16, 22), MUTED);
        label.alignment = TextAlignmentOptions.MidlineRight;

        HPView view = root.gameObject.AddComponent<HPView>();
        view.configure(icons, label, icon_size, spacing);
        return view;
    }

    private static Image image(RectTransform parent, string name, Color color, float x, float y, float w, float h, Sprite sprite)
    {
        RectTransform r = rect(name, parent);
        place_top_left(r, x, y, w, h);
        Image img = r.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.type = sprite != null ? Image.Type.Sliced : Image.Type.Simple;
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    private static TextMeshProUGUI text(RectTransform parent, string name, string value, float x, float y, float w, float h,
            float size, Color color, FontStyles style = FontStyles.Normal)
    {
        RectTransform r = rect(name, parent);
        place_top_left(r, x, y, w, h);
        TextMeshProUGUI t = r.gameObject.AddComponent<TextMeshProUGUI>();
        if (font != null)
            t.font = font;
        t.text = value;
        t.fontSize = size;
        t.fontStyle = style;
        t.color = color;
        t.alignment = TextAlignmentOptions.TopLeft;
        t.raycastTarget = false;
        t.richText = true;
        return t;
    }

    private static void restyle(TextMeshProUGUI t, float size, Color color)
    {
        if (t == null)
            return;
        if (font != null)
            t.font = font;
        t.fontSize = size;
        t.enableAutoSizing = false;
        t.color = color;
        t.raycastTarget = false;
    }

    private static RectTransform rect(string name, Transform parent)
    {
        GameObject go = new(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        RectTransform r = (RectTransform)go.transform;
        r.SetParent(parent, false);
        return r;
    }

    // Positions inside a parent, measured from its top-left corner like the mockup.
    private static void place_top_left(RectTransform r, float x, float y, float w, float h)
    {
        place(r, new Vector2(0, 1), new Vector2(x, -y), new Vector2(w, h), new Vector2(0, 1));
    }

    private static void place(RectTransform r, Vector2 anchor, Vector2 position, Vector2 size, Vector2? pivot = null)
    {
        r.anchorMin = r.anchorMax = anchor;
        r.pivot = pivot ?? new Vector2(anchor.x, 1);
        r.sizeDelta = size;
        r.anchoredPosition = position;
        r.localScale = Vector3.one;
    }

    private static void stretch(RectTransform r, float inset = 0)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.pivot = new Vector2(0.5f, 0.5f);
        r.offsetMin = new Vector2(inset, inset);
        r.offsetMax = new Vector2(-inset, -inset);
    }

    private static void deactivate(Transform target)
    {
        if (target != null)
            target.gameObject.SetActive(false);
    }

    // A white 64x64 rounded rectangle (radius 16), 9-sliced with a 20 px border.
    private static Sprite create_panel_sprite()
    {
        const int SIZE = 64;
        const float RADIUS = 16.0f;
        Texture2D texture = new(SIZE, SIZE, TextureFormat.RGBA32, false) {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
        };
        Color32[] pixels = new Color32[SIZE * SIZE];
        for (int y = 0; y < SIZE; y++)
        {
            for (int x = 0; x < SIZE; x++)
            {
                float cx = Mathf.Clamp(x + 0.5f, RADIUS, SIZE - RADIUS);
                float cy = Mathf.Clamp(y + 0.5f, RADIUS, SIZE - RADIUS);
                float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                byte alpha = (byte)(255 * Mathf.Clamp01(RADIUS - distance + 0.5f));
                pixels[y * SIZE + x] = new Color32(255, 255, 255, alpha);
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, SIZE, SIZE), new Vector2(0.5f, 0.5f), 100.0f, 0,
            SpriteMeshType.FullRect, new Vector4(20, 20, 20, 20));
    }

    private static Color hex(int rgb)
    {
        return new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 0xFF);
    }
}
