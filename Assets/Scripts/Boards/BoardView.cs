using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class BoardView : MonoBehaviour
{
    public float square_width = 1.0f, square_height = 1.0f;
    [SerializeField]
    private Sprite black_square_sprite = null, white_square_sprite = null;
    [SerializeField]
    private GameObject square_prefab = null, highlight_prefab = null;
    public IBoard board { get; private set; } = new Board();
    private List<List<GameObject>> squares, highlights;
    void Awake()
    {
        init_squares();
        Locator.board = board;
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
                GameObject square = Instantiate(square_prefab, transform);
                square.name = string.Format("Square({0}, {1})", x, y);
                square.GetComponent<SpriteRenderer>().sprite = (y + x) % 2 == 0 ? white_square_sprite : black_square_sprite;
                square.transform.localPosition = get_local_pos(new Vector2Int(x, y));
                square.transform.localScale = new Vector3(square_width, square_height);
                int tx = x, ty = y;
                square.GetComponent<SquareView>().mouse_down += () => {
                    on_click(new Vector2Int(tx, ty));
                };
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

    public Vector2 get_world_pos(Vector2Int pos)
    {
        Vector2 local_pos = get_local_pos(pos);
        return transform.localToWorldMatrix * new Vector4(local_pos.x, local_pos.y, 0.0f, 1);
    }

    public void highlight_placable_squares(HandlerManager<IPrePlacementHandler> handlers)
    {
        foreach (Vector2Int pos in board.get_placable_pos(handlers, Team.WHITE))
            set_highlight(pos, enabled);
    }

    public void unhighlight_squares()
    {
        for (int y = 0; y < board.height; y++)
            for (int x = 0; x < board.width; x++)
                highlights[y][x].GetComponent<SpriteRenderer>().enabled = false;
    }

    private void on_click(Vector2Int pos)
    {
        Locator.event_manager.notify(new SquareClickEvent(pos));
    }
}
