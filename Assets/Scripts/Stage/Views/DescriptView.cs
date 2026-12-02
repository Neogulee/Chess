using System.Collections.Generic;
using System.Linq;
using Board;
using Board.PieceEffect;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


// The inspector panel: describes the selected card, or the piece under the cursor.
public class DescriptView : MonoBehaviour
{
    private const int GRID_COLUMNS = 5, GRID_ROWS = 4, GRID_ORIGIN_COLUMN = 2;
    private static readonly Color GRID_EMPTY = new Color32(0x33, 0x3B, 0x40, 0xFF);
    private static readonly Color GRID_ORIGIN = new Color32(0xE8, 0xEC, 0xEF, 0xFF);
    private const string MUTED = "#A3AEB6";

    // Optional parts; without them everything is written into the body text, as before.
    [SerializeField]
    private TextMeshProUGUI caption_text = null, title_text = null;
    [SerializeField]
    private RectTransform move_grid = null;

    private TextMeshProUGUI text;
    private Image[] grid_cells = null;
    private IBoard board = null;
    private Card selected_card = null;
    private Piece selected_piece = null;

    void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
        create_grid();

        IEventManager event_manager = StageLocator.event_manager;
        event_manager.register<CardSelectedEvent>(on_card_selected);
        event_manager.register<SquareMouseEnteredEvent>(on_square_entered);
        event_manager.register<SquareMouseExitedEvent>(on_square_exited);
    }

    public void configure(TextMeshProUGUI caption_text, TextMeshProUGUI title_text, RectTransform move_grid)
    {
        this.caption_text = caption_text;
        this.title_text = title_text;
        this.move_grid = move_grid;
        create_grid();
        update_description();
    }

    public void init(IBoard board)
    {
        this.board = board;
        update_description();
    }

    private void show(string caption, string title, string body, PieceInfo moves_of = null, Team team = Team.WHITE)
    {
        if (text == null)
            return;

        if (caption_text != null)
            caption_text.text = caption;
        if (title_text != null)
            title_text.text = title;
        else if (!string.IsNullOrEmpty(title))
            body = $"<size=130%><b>{title}</b></size>\n\n{body}";
        text.text = body;
        update_grid(moves_of, team);
    }

    private void show_piece(string caption, string title, PieceInfo piece_info,
            IEnumerable<PieceEffectInfo> effects, Team team, string hint)
    {
        string body = $"<b>이동</b>  {PieceNames.describe_moves(piece_info)}\n";
        if (PieceNames.can_bounce(piece_info))
            body += $"<color={MUTED}>벽에 닿으면 반대 방향으로 튕깁니다</color>\n";

        List<PieceEffectInfo> effect_list = effects.ToList();
        body += "\n<b>효과</b>\n";
        if (effect_list.Count == 0)
            body += $"<color={MUTED}>없음</color>\n";
        foreach (PieceEffectInfo effect in effect_list)
            body += $"{PieceEffectIconManager.get_icon_string(effect)} <b>{effect.effect_name}</b>  "
                + $"<color={MUTED}>{effect.description}</color>\n";

        if (!string.IsNullOrEmpty(hint))
            body += $"\n<color={MUTED}>{hint}</color>";
        show(caption, title, body, piece_info, team);
    }

    private void update_description()
    {
        if (selected_card is PieceCard piece_card)
            show_piece("선택한 카드", $"{PieceNames.of(piece_card.piece_info)} 기물 카드",
                piece_card.piece_info, piece_card.piece_effects, Team.WHITE,
                "파란 점선 칸을 클릭해 배치합니다");
        else if (selected_card is SpellCard spell_card)
            show("선택한 카드", spell_card.spell_info.spell_name, spell_card.spell_info.description);
        else if (selected_piece != null)
            show_piece(selected_piece.team == Team.WHITE ? "아군 기물" : "적 기물",
                PieceNames.of(selected_piece.info), selected_piece.info,
                selected_piece.effects.Select(x => x.info), selected_piece.team, null);
        else
            show("정보", "", $"<color={MUTED}>카드를 고르거나 기물 위에 마우스를 올리면\n자세한 정보가 표시됩니다</color>");
    }

    private void create_grid()
    {
        if (move_grid == null)
            return;

        GridLayoutGroup layout = move_grid.GetComponent<GridLayoutGroup>();
        if (layout == null)
        {
            layout = move_grid.gameObject.AddComponent<GridLayoutGroup>();
            float size = Mathf.Floor(Mathf.Min(move_grid.rect.width / GRID_COLUMNS, move_grid.rect.height / GRID_ROWS)) - 3;
            layout.cellSize = new Vector2(Mathf.Max(size, 8), Mathf.Max(size, 8));
            layout.spacing = new Vector2(3, 3);
        }
        layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        layout.constraintCount = GRID_COLUMNS;
        layout.startCorner = GridLayoutGroup.Corner.UpperLeft;

        grid_cells = new Image[GRID_COLUMNS * GRID_ROWS];
        for (int i = 0; i < grid_cells.Length; i++)
        {
            GameObject cell = new("Cell " + i, typeof(RectTransform), typeof(Image));
            cell.transform.SetParent(move_grid, false);
            grid_cells[i] = cell.GetComponent<Image>();
            grid_cells[i].raycastTarget = false;
        }
        update_grid(null, Team.WHITE);
    }

    // Cells are laid out top row first; the piece sits on the bottom row.
    private void set_cell(int x, int y, Color color)
    {
        int column = GRID_ORIGIN_COLUMN + x;
        int row = GRID_ROWS - 1 - y;
        if (column < 0 || column >= GRID_COLUMNS || row < 0 || row >= GRID_ROWS)
            return;
        grid_cells[row * GRID_COLUMNS + column].color = color;
    }

    private void update_grid(PieceInfo piece_info, Team team)
    {
        if (grid_cells == null)
            return;

        move_grid.gameObject.SetActive(piece_info != null);
        if (piece_info == null)
            return;

        foreach (Image cell in grid_cells)
            cell.color = GRID_EMPTY;

        Color target = TeamPalette.of(team);
        Color mirrored = TeamPalette.with_alpha(target, 0.35f);
        Vector2Int pos = Vector2Int.zero;
        foreach (Vector2Int step in piece_info.moves ?? new List<Vector2Int>())
        {
            pos += new Vector2Int(step.x, Mathf.Abs(step.y));
            if (pos.x != 0)
                set_cell(-pos.x, pos.y, mirrored);
            set_cell(pos.x, pos.y, target);
        }
        set_cell(0, 0, GRID_ORIGIN);
    }

    private void on_card_selected(CardSelectedEvent param)
    {
        selected_card = param.card;
        update_description();
    }

    private void on_square_entered(SquareMouseEnteredEvent param)
    {
        IEntity entity = board?.get_entity(param.pos);
        if (entity?.get_component<Piece>() is Piece piece) {
            selected_piece = piece;
            update_description();
        }
    }

    private void on_square_exited(SquareMouseExitedEvent param)
    {
        selected_piece = null;
        update_description();
    }
}
