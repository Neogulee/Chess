using System;
using UnityEngine;


public class ArrowDrawer : MonoBehaviour
{
    [SerializeField]
    private GameObject arrow_prefab;
    [SerializeField]
    private float width = 0.2f;
    private float arrow_height = 0.5f;
    private static readonly int START_TIME_ID = Shader.PropertyToID("_StartTime");
    private MaterialPropertyBlock property_block;

    void Awake()
    {
        Locator.arrow_drawer = this;
        property_block = new MaterialPropertyBlock();
    }

    public GameObject draw(Vector2 from, Vector2 to, Color color = new Color(), Vector2 offset = new Vector2(), float blink_start_time = 0.0f)
    {
        GameObject arrow = Instantiate(arrow_prefab, transform);

        to -= (to - from).normalized * arrow_height;
        Vector2 delta = to - from;
        float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;

        Transform body = arrow.transform.Find("Body");
        body.localScale = new Vector2(delta.magnitude, width);
        body.Rotate(0.0f, 0.0f, angle);
        body.position = (from + to) / 2.0f;
        SpriteRenderer body_renderer = body.GetComponent<SpriteRenderer>();
        body_renderer.color = color;
        set_start_time(body_renderer, blink_start_time);

        Transform head = arrow.transform.Find("Head");
        head.position = to;
        head.Rotate(0.0f, 0.0f, angle);
        SpriteRenderer head_renderer = head.GetComponent<SpriteRenderer>();
        head_renderer.color = color;
        set_start_time(head_renderer, blink_start_time);

        arrow.transform.position = offset;
        return arrow;
    }

    // Accessing renderer.material would instantiate a material per arrow, which is never released.
    private void set_start_time(Renderer target, float start_time)
    {
        target.GetPropertyBlock(property_block);
        property_block.SetFloat(START_TIME_ID, start_time);
        target.SetPropertyBlock(property_block);
    }
}