using System.Collections.Generic;
using UnityEngine;


public class BoardView : MonoBehaviour
{
    public float square_width = 64.0f, square_height = 64.0f;
    [SerializeField]
    private Sprite black_square_sprite = null, white_square_sprite = null;
    private IBoard board = new Board();
    void Awake()
    {
        init_squares();
    }

    private void init_squares()
    {
        for (int y = 0; y < board.height; y++)
        {
            for (int x = 0; x < board.width; x++)
            {
                GameObject square = new GameObject("square");
                square.transform.parent = transform;
                square.AddComponent<SpriteRenderer>();
                square.GetComponent<SpriteRenderer>().sprite = (y + x) % 2 == 0 ? white_square_sprite : black_square_sprite;
                square.transform.localPosition = get_local_pos(new Vector2Int(x, y));
            }
        }
    }

    public Vector2 get_local_pos(Vector2Int pos)
    {
        float x = square_width * (-(board.width - 1) / 2.0f + pos.x);
        float y = square_height * (-(board.height - 1) / 2.0f + pos.y);
        return new Vector2(x, y);
    }
}
