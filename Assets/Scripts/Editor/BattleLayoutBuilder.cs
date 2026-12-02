using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


// Rebuilds the battle screen HUD from the approved mockup (1920x1080 reference).
// Run once from Tools > Chess > Apply Battle Layout with BattleScene open, check the result and save the scene.
public static class BattleLayoutBuilder
{
    private const string SCENE_NAME = "BattleScene";
    private const string HUD_NAME = "Battle HUD";
    private const string FONT_GUID = "d69c2fc886bed4444beb603a05e0fb62";  // NanumGothic SDF
    private const string PANEL_SPRITE_PATH = "Assets/Resources/Sprites/UIs/rounded panel.png";
    private const string HIGHLIGHT_MATERIAL_PATH = "Assets/Resources/Materials/HighlightMaterial.mat";

    private const float PIXELS_PER_UNIT = 108.0f;  // 1080 px over an orthographic size of 5
    private const float SQUARE = 100.0f / PIXELS_PER_UNIT;
    // The board area of the mockup: centered at x 960, y 412 (from the top), 100 px squares, 10 px frame.
    private const float BOARD_CENTER_Y = 412.0f;
    private static float frame_width => Board.GameRules.BOARD_WIDTH * 100.0f + 20.0f;
    private static float frame_height => Board.GameRules.BOARD_HEIGHT * 100.0f + 20.0f;
    private static float frame_top => BOARD_CENTER_Y - frame_height / 2.0f;
    private static float frame_bottom => BOARD_CENTER_Y + frame_height / 2.0f;

    private static readonly Color BACKGROUND = Hex(0x1E2326);
    private static readonly Color BOARD_FRAME = Hex(0x1A1F22);
    private static readonly Color PANEL = Hex(0x252B2F);
    private static readonly Color PANEL_BORDER = Hex(0x343C42);
    private static readonly Color PANEL_INSET = Hex(0x2C3338);
    private static readonly Color TEXT = Hex(0xE8ECEF);
    private static readonly Color MUTED = Hex(0xA3AEB6);

    private static TMP_FontAsset font;
    private static Sprite panel_sprite;

    [MenuItem("Tools/Chess/Apply Battle Layout")]
    public static void apply()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != SCENE_NAME)
        {
            EditorUtility.DisplayDialog("Battle Layout", $"{SCENE_NAME}를 먼저 열어 주세요.", "확인");
            return;
        }

        Canvas canvas = find_root(scene, "Canvas")?.GetComponent<Canvas>();
        StageUIManager ui_manager = find_root(scene, "UI")?.GetComponent<StageUIManager>();
        if (canvas == null || ui_manager == null)
        {
            EditorUtility.DisplayDialog("Battle Layout", "Canvas 또는 UI(StageUIManager) 오브젝트를 찾지 못했습니다.", "확인");
            return;
        }
        if (canvas.transform.Find(HUD_NAME) != null)
        {
            EditorUtility.DisplayDialog("Battle Layout", "이미 적용되어 있습니다. 보드 크기만 맞추려면 Tools/Chess/Fit Board To Rules를 쓰세요.", "확인");
            return;
        }

        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(FONT_GUID));
        if (font == null)
            Debug.LogWarning("NanumGothic SDF font asset was not found; Korean text may not render.");
        panel_sprite = ensure_panel_sprite();

        Undo.SetCurrentGroupName("Apply Battle Layout");
        int undo_group = Undo.GetCurrentGroup();

        setup_camera(scene);
        setup_board(scene);
        setup_canvas(canvas);
        tint_highlight_material();

        RectTransform hud = new GameObject(HUD_NAME, typeof(RectTransform)).GetComponent<RectTransform>();
        Undo.RegisterCreatedObjectUndo(hud.gameObject, "Create Battle HUD");
        hud.SetParent(canvas.transform, false);
        hud.SetAsFirstSibling();  // behind the hand
        stretch(hud);

        build_board_captions(hud);
        HPView enemy_hp = build_enemy_panel(hud, scene, out TextMeshProUGUI stage_label, out TextMeshProUGUI enemy_hand);
        BattleLogView log_view = build_log_panel(hud);
        HPView player_hp = build_player_panel(hud);
        TurnView turn_view = build_turn_panel(hud, stage_label, enemy_hand);
        build_inspector(hud, scene);
        build_end_turn_button(hud);
        setup_hand(scene);

        rewire_ui_manager(ui_manager, player_hp, enemy_hp, turn_view, log_view);
        deactivate(scene, "UI/White HP");
        deactivate(scene, "UI/Black HP");
        deactivate(scene, "UI/End Turn Button");
        deactivate(scene, "Canvas/Descriptor");

        Undo.CollapseUndoOperations(undo_group);
        EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Battle layout applied. Check the Game view at 1920x1080 and save the scene.");
    }

    // Re-fits the board frame and the board captions to Board.GameRules after the board size changed.
    [MenuItem("Tools/Chess/Fit Board To Rules")]
    public static void fit_board()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != SCENE_NAME)
        {
            EditorUtility.DisplayDialog("Battle Layout", $"{SCENE_NAME}를 먼저 열어 주세요.", "확인");
            return;
        }

        setup_board(scene);
        GameObject top = find(scene, $"Canvas/{HUD_NAME}/Enemy Side Caption");
        GameObject bottom = find(scene, $"Canvas/{HUD_NAME}/Player Side Caption");
        GameObject legend = find(scene, $"Canvas/{HUD_NAME}/Arrow Legend");
        if (top != null)
            move_rect(top, new Vector2(0, -(frame_top - 38)));
        if (bottom != null)
            move_rect(bottom, new Vector2(-(frame_width / 2 - 100), -(frame_bottom + 10)));
        if (legend != null)
            move_rect(legend, new Vector2(frame_width / 2 - 100, -(frame_bottom + 10)));
        EditorSceneManager.MarkSceneDirty(scene);
    }

    private static void move_rect(GameObject go, Vector2 position)
    {
        RectTransform r = go.GetComponent<RectTransform>();
        Undo.RecordObject(r, "Move " + go.name);
        r.anchoredPosition = position;
    }

    // ---------------------------------------------------------------- world

    private static void setup_camera(Scene scene)
    {
        Camera camera = find_root(scene, "Main Camera")?.GetComponent<Camera>();
        if (camera == null)
            return;
        Undo.RecordObject(camera, "Camera background");
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = BACKGROUND;
    }

    private static void setup_board(Scene scene)
    {
        GameObject board = find_root(scene, "Board");
        if (board == null)
            return;

        // The board frame sits at x 750..1170, y 52..772 of the 1920x1080 reference.
        Undo.RecordObject(board.transform, "Board position");
        board.transform.position = new Vector3(0.0f, (540.0f - BOARD_CENTER_Y) / PIXELS_PER_UNIT, board.transform.position.z);

        BoardView board_view = board.GetComponent<BoardView>();
        if (board_view != null)
        {
            Undo.RecordObject(board_view, "Board squares");
            board_view.square_width = SQUARE;
            board_view.square_height = SQUARE;
        }

        Transform background = board.transform.Find("Background");
        if (background != null)
        {
            Undo.RecordObject(background, "Board frame");
            background.localScale = new Vector3(frame_width / PIXELS_PER_UNIT, frame_height / PIXELS_PER_UNIT, 1.0f);
            SpriteRenderer frame = background.GetComponent<SpriteRenderer>();
            if (frame != null)
            {
                Undo.RecordObject(frame, "Board frame color");
                frame.color = BOARD_FRAME;
            }
        }
    }

    private static void tint_highlight_material()
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(HIGHLIGHT_MATERIAL_PATH);
        if (material == null || !material.HasProperty("_Color"))
            return;
        Undo.RecordObject(material, "Highlight color");
        material.SetColor("_Color", TeamPalette.player);
        EditorUtility.SetDirty(material);
    }

    // ---------------------------------------------------------------- canvas

    private static void setup_canvas(Canvas canvas)
    {
        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler == null)
            return;
        Undo.RecordObject(scaler, "Canvas scaler");
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 1.0f;
    }

    private static void build_board_captions(RectTransform hud)
    {
        // Centered on the board (x 960).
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

    private static HPView build_enemy_panel(RectTransform hud, Scene scene,
            out TextMeshProUGUI stage_label, out TextMeshProUGUI enemy_hand)
    {
        RectTransform panel = panel_left(hud, "Enemy Panel", 52, 332);
        portrait(panel, TeamPalette.enemy, 24, 24, 112);
        stage_label = text(panel, "Stage Label", "적 지휘관  |  스테이지 1", 152, 26, 304, 24, 18, MUTED);
        text(panel, "Name", "[적 지휘관 이름]", 152, 52, 304, 40, 28, TEXT, FontStyles.Bold);
        HPView hp = hp_view(panel, "Enemy HP", 152, 100, 304, 20, 2);

        RectTransform rule_box = inset(panel, "Rule Box", 24, 152, 432, 132);
        text(rule_box, "Rule Title", "스테이지 규칙", 16, 12, 400, 22, 16, MUTED);
        GameObject rule_view = find(scene, "Canvas/Rule View");
        if (rule_view != null)
        {
            RectTransform rule_rect = rule_view.GetComponent<RectTransform>();
            Undo.SetTransformParent(rule_rect, rule_box, "Move rule view");
            Undo.RecordObject(rule_rect, "Rule view layout");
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

        BattleLogView log_view = log_text.gameObject.AddComponent<BattleLogView>();
        set(log_view, "text", log_text);
        return log_view;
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
        text(panel, "Hint", "카드를 골라 파란 칸에 배치한 뒤 턴을 종료하세요", 28, 140, 428, 44, 17, MUTED);

        TurnView turn_view = panel.gameObject.AddComponent<TurnView>();
        set(turn_view, "title", title);
        set(turn_view, "turn_label", turn);
        set(turn_view, "status", status);
        set(turn_view, "stage_label", stage_label);
        set(turn_view, "enemy_hand", enemy_hand);
        set(turn_view, "accent", accent);
        return turn_view;
    }

    private static void build_inspector(RectTransform hud, Scene scene)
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

        GameObject descriptor = find(scene, "Canvas/Descriptor/Text");
        if (descriptor == null)
        {
            Debug.LogWarning("Canvas/Descriptor/Text was not found; the inspector has no DescriptView.");
            return;
        }

        RectTransform body = descriptor.GetComponent<RectTransform>();
        Undo.SetTransformParent(body, panel, "Move descriptor");
        Undo.RecordObject(body, "Descriptor layout");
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
        {
            set(descript_view, "caption_text", caption);
            set(descript_view, "title_text", title);
            set(descript_view, "move_grid", grid);
        }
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
        colors.disabledColor = Hex(0x3A4248);
        colors.colorMultiplier = 1.0f;
        button.colors = colors;

        text(root, "Label", "턴 종료", 32, 20, 300, 48, 36, Color.white, FontStyles.Bold);
        text(root, "Subline", "배치한 기물이 한꺼번에 이동합니다", 32, 70, 340, 24, 17, TeamPalette.with_alpha(Color.white, 0.75f));

        RectTransform key = rect("Key", root);
        place_top_left(key, 372, 36, 80, 40);
        Image key_background = key.gameObject.AddComponent<Image>();
        key_background.sprite = panel_sprite;
        key_background.type = Image.Type.Sliced;
        key_background.color = TeamPalette.with_alpha(Color.white, 0.18f);
        key_background.raycastTarget = false;
        TextMeshProUGUI key_label = text(key, "Label", "Space", 0, 0, 80, 40, 18, Color.white);
        key_label.alignment = TextAlignmentOptions.Center;

        EndTurnButton end_turn = root.gameObject.AddComponent<EndTurnButton>();
        set(end_turn, "button", button);
        UnityEventTools.AddPersistentListener(button.onClick, end_turn.request);
    }

    private static void setup_hand(Scene scene)
    {
        GameObject card_manager = find(scene, "Canvas/Card Manager");
        if (card_manager == null)
            return;

        // Cards are 210x280; at 0.72 they become about 150x200 with their centers 136 px above the bottom edge.
        RectTransform hand = card_manager.GetComponent<RectTransform>();
        Undo.RecordObject(hand, "Hand layout");
        hand.anchoredPosition = new Vector2(0, 136);
        hand.sizeDelta = new Vector2(1160, 300);
        hand.localScale = new Vector3(0.72f, 0.72f, 1.0f);

        GridPositioner positioner = card_manager.GetComponent<GridPositioner>();
        if (positioner != null)
        {
            Undo.RecordObject(positioner, "Hand spacing");
            positioner.spacing = new Vector2(20, 0);
        }
    }

    private static void rewire_ui_manager(StageUIManager ui_manager, HPView player_hp, HPView enemy_hp,
            TurnView turn_view, BattleLogView log_view)
    {
        SerializedObject serialized = new(ui_manager);
        SerializedProperty views = serialized.FindProperty("team_views");
        for (int i = 0; i < views.arraySize; i++)
        {
            SerializedProperty view = views.GetArrayElementAtIndex(i);
            int team = view.FindPropertyRelative("team").intValue;
            view.FindPropertyRelative("hp_view").objectReferenceValue = team == (int)Board.Team.WHITE ? player_hp : enemy_hp;
        }
        serialized.FindProperty("turn_view").objectReferenceValue = turn_view;
        serialized.FindProperty("log_view").objectReferenceValue = log_view;
        serialized.ApplyModifiedProperties();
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
        set(view, "icon_root", icons);
        set(view, "label", label);
        set_float(view, "icon_size", icon_size);
        set_float(view, "spacing", spacing);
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
        Undo.RecordObject(t, "Restyle text");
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
        RectTransform r = go.GetComponent<RectTransform>();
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

    private static void set(Object target, string property, Object value)
    {
        SerializedObject serialized = new(target);
        SerializedProperty p = serialized.FindProperty(property);
        if (p == null)
        {
            Debug.LogWarning($"{target.GetType().Name}.{property} was not found.");
            return;
        }
        p.objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void set_float(Object target, string property, float value)
    {
        SerializedObject serialized = new(target);
        SerializedProperty p = serialized.FindProperty(property);
        if (p == null)
        {
            Debug.LogWarning($"{target.GetType().Name}.{property} was not found.");
            return;
        }
        p.floatValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------------------------------------------------------------- scene lookup

    private static GameObject find_root(Scene scene, string name)
    {
        return scene.GetRootGameObjects().FirstOrDefault(go => go.name == name);
    }

    // Finds inactive objects too, by "Root/Child/Child" path.
    private static GameObject find(Scene scene, string path)
    {
        string[] parts = path.Split('/');
        GameObject root = find_root(scene, parts[0]);
        if (root == null)
            return null;
        if (parts.Length == 1)
            return root;
        Transform child = root.transform.Find(string.Join("/", parts.Skip(1)));
        return child != null ? child.gameObject : null;
    }

    private static void deactivate(Scene scene, string path)
    {
        GameObject go = find(scene, path);
        if (go == null)
            return;
        Undo.RecordObject(go, "Deactivate " + go.name);
        go.SetActive(false);
    }

    // ---------------------------------------------------------------- assets

    // A white 64x64 rounded rectangle (radius 16) imported as a 9-sliced sprite.
    private static Sprite ensure_panel_sprite()
    {
        Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(PANEL_SPRITE_PATH);
        if (existing != null)
            return existing;

        const int SIZE = 64;
        const float RADIUS = 16.0f;
        Texture2D texture = new(SIZE, SIZE, TextureFormat.RGBA32, false);
        for (int y = 0; y < SIZE; y++)
        {
            for (int x = 0; x < SIZE; x++)
            {
                float cx = Mathf.Clamp(x + 0.5f, RADIUS, SIZE - RADIUS);
                float cy = Mathf.Clamp(y + 0.5f, RADIUS, SIZE - RADIUS);
                float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                float alpha = Mathf.Clamp01(RADIUS - distance + 0.5f);
                texture.SetPixel(x, y, new Color(1, 1, 1, alpha));
            }
        }
        texture.Apply();
        File.WriteAllBytes(PANEL_SPRITE_PATH, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(PANEL_SPRITE_PATH);

        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(PANEL_SPRITE_PATH);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100;
        importer.spriteBorder = new Vector4(20, 20, 20, 20);
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.filterMode = FilterMode.Bilinear;
        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(PANEL_SPRITE_PATH);
    }

    private static Color Hex(int rgb)
    {
        return new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 0xFF);
    }
}
