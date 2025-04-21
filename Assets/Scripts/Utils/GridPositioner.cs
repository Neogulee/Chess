using System;
using UnityEngine;


public class GridPositioner : MonoBehaviour
{
    public Vector2 element_size, bounds_size;
    public Vector2Int count;
    public Vector2 get_pos(int idx, bool is_dense=false)
    {
        if (count.magnitude <= 1)
            return transform.position;
        
        Vector2 inner_size = bounds_size;
        if (is_dense)
            inner_size = Vector2.Min(element_size * count, inner_size);
        Vector2 half_size = (inner_size - element_size) / 2.0f;

        Vector2 pos = transform.position;
        if (count.x > 1)
            pos.x = Mathf.Lerp(-half_size.x, half_size.x, (float)(idx % count.x) / (count.x - 1));
        if (count.y > 1)
            pos.y = Mathf.Lerp(-half_size.y, half_size.y, (float)(idx / count.x) / (count.y - 1));
        return pos;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, bounds_size);
    }
}