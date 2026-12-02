using System;
using System.Collections.Generic;
using System.Linq;
using Board;
using UnityEngine;


public class BoardView : MonoBehaviour
{
    public float square_width = 1.0f, square_height = 1.0f;
    [SerializeField]
    private Sprite black_square_sprite = null, white_square_sprite = null;
    [SerializeField]
    private GameObject square_prefab = null, highlight_prefab = null;
    private int width, height;
    private List<List<GameObject>> squares, highlights;

    public void init(int width, int height)
    {
        this.width = width;
        this.height = height;
        init_squares();
    }

    private void init_squares()
    {
        squares = new();
        highlights = new();
        for (int y = 0; y < height; y++)
        {
            squares.Add(new());
            highlights.Add(new());
            for (int x = 0; x < width; x++)
            {
                GameObject square = Instantiate(square_prefab, transform);
                square.name = string.Format("Square({0}, {1})", x, y);
                square.GetComponent<SpriteRenderer>().sprite = (y + x) % 2 == 0 ? white_square_sprite : black_square_sprite;
                square.transform.localPosition = get_local_pos(new Vector2Int(x, y));
                square.transform.localScale = new Vector3(square_width, square_height);
                int tx = x, ty = y;
                SquareView square_view = square.GetComponent<SquareView>();
                square_view.mouse_down += () => { on_clicked(new Vector2Int(tx, ty)); };
                square_view.mouse_entered += () => { on_mouse_entered(new Vector2Int(tx, ty)); };
                square_view.mouse_exited += () => { on_mouse_exited(new Vector2Int(tx, ty)); };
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
        if (highlights is null || pos.y < 0 || pos.y >= height || pos.x < 0 || pos.x >= width)
            return;
        highlights[pos.y][pos.x].GetComponent<SpriteRenderer>().enabled = enabled;
    }

    public Vector2 get_local_pos(Vector2Int pos)
    {
        float x = square_width * (-(width - 1) / 2.0f + pos.x);
        float y = square_height * (-(height - 1) / 2.0f + pos.y);
        return new Vector2(x, y);
    }

    public Vector2 get_world_pos(Vector2Int pos)
    {
        Vector2 local_pos = get_local_pos(pos);
        return transform.localToWorldMatrix * new Vector4(local_pos.x, local_pos.y, 0.0f, 1);
    }

    public void unhighlight_squares()
    {
        if (highlights is null)
            return;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                if (highlights[y][x] != null
                        && highlights[y][x].GetComponent<SpriteRenderer>() is var renderer)
                    renderer.enabled = false;
    }

    private void on_clicked(Vector2Int pos)
    {
        StageLocator.event_manager.notify(new SquareClickedEvent(pos));
    }

    private void on_mouse_entered(Vector2Int pos)
    {
        StageLocator.event_manager.notify(new SquareMouseEnteredEvent(pos));
    }
    
    private void on_mouse_exited(Vector2Int pos)
    {
        StageLocator.event_manager.notify(new SquareMouseExitedEvent(pos));
    }
}
