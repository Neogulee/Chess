using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class BoardView : MonoBehaviour
{
    public float square_width = 1.0f, square_height = 1.0f;
    [SerializeField]
    private Sprite black_square_sprite = null, white_square_sprite = null;
    [SerializeField]
    private GameObject highlight_prefab = null;
    private IBoard board = new Board();
    private List<List<GameObject>> squares, highlights;
    void Awake()
    {
        init_squares();
        Locator.event_manager.register<CardMouseEnterEvent>(on_card_mouse_enter);
        Locator.event_manager.register<CardMouseExitEvent>(on_card_mouse_exit);
    }

    private void init_squares()
    {
        squares = new();
        highlights = new();
        for (int y = 0; y < board.height; y++)
        {
            squares.Add(new());
            highlights.Add(new());
            for (int x = 0; x < board.width; x++)
            {
                GameObject square = new(string.Format("Square({0}, {1})", x, y));
                square.transform.parent = transform;
                square.AddComponent<SpriteRenderer>();
                square.GetComponent<SpriteRenderer>().sprite = (y + x) % 2 == 0 ? white_square_sprite : black_square_sprite;
                square.transform.localPosition = get_local_pos(new Vector2Int(x, y));
                square.transform.localScale = new Vector3(square_width, square_height);
                squares.Last().Add(square);

                GameObject highlight = Instantiate(highlight_prefab, square.transform);
                highlight.name = "Highlight";
                SpriteRenderer highlight_renderer = highlight.GetComponent<SpriteRenderer>();
                highlight_renderer.enabled = false;
                highlights.Last().Add(highlight);
            }
        }
    }

    public void set_highlight(Vector2Int pos, bool enabled)
    {
        highlights[pos.y][pos.x].GetComponent<SpriteRenderer>().enabled = enabled;
    }

    public Vector2 get_local_pos(Vector2Int pos)
    {
        float x = square_width * (-(board.width - 1) / 2.0f + pos.x);
        float y = square_height * (-(board.height - 1) / 2.0f + pos.y);
        return new Vector2(x, y);
    }

    public void set_highlight_placable_squares(bool enabled)
    {
        foreach (Vector2Int pos in board.get_placable_pos())
            set_highlight(pos, enabled);
    }

    private void on_card_mouse_enter(IEventParam param)
    {
        CardMouseEnterEvent args = (CardMouseEnterEvent)param;
        set_highlight_placable_squares(true);
    }
    
    private void on_card_mouse_exit(IEventParam param)
    {
        CardMouseExitEvent args = (CardMouseExitEvent)param;
        set_highlight_placable_squares(false);
    }
}
