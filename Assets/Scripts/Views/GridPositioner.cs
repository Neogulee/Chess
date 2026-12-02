using System;
using UnityEngine;


public class GridPositioner : MonoBehaviour
{
    public Vector2 element_size;
    public Vector2Int count;
    // Gap between elements in dense mode.
    public Vector2 spacing = Vector2.zero;

    // Read every time: the HUD may resize the hand at runtime (BattleHud).
    private Vector2 bounds_size => ((RectTransform)transform).sizeDelta;

    public Vector2 get_pos(int idx, bool is_dense=false)
    {
        Vector2 inner_size = bounds_size;
        if (is_dense)
            inner_size = Vector2.Min(element_size * count + spacing * (count - Vector2Int.one), inner_size);
        Vector2 half_size = (inner_size - element_size) / 2.0f;

        Vector2 pos = Vector2.zero;
        if (count.x > 1)
            pos.x = Mathf.Lerp(-half_size.x, half_size.x, (float)(idx % count.x) / (count.x - 1));
        if (count.y > 1)
            pos.y = Mathf.Lerp(half_size.y, -half_size.y, (float)(idx / count.x) / (count.y - 1));
        return pos;
    }
}