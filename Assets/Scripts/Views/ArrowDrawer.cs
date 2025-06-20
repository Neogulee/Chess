using System;
using UnityEngine;


public class ArrowDrawer : MonoBehaviour
{
    [SerializeField]
    private GameObject arrow_prefab;
    [SerializeField]
    private float width = 0.2f;

    void Awake()
    {
        Locator.arrow_drawer = this;    
    }

    public GameObject draw(Vector2 from, Vector2 to, Color color = new Color(), Vector2 offset = new Vector2())
    {
        GameObject arrow = Instantiate(arrow_prefab, transform);

        Vector2 delta = to - from;
        float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;

        Transform body = arrow.transform.Find("Body");
        body.localScale = new Vector2(delta.magnitude, width);
        body.Rotate(0.0f, 0.0f, angle);
        body.position = (from + to) / 2.0f;
        body.GetComponent<SpriteRenderer>().color = color;

        Transform head = arrow.transform.Find("Head");
        head.position = to - delta.normalized * 0.3f;
        head.Rotate(0.0f, 0.0f, angle);
        head.GetComponent<SpriteRenderer>().color = color;

        arrow.transform.position = offset;
        return arrow;
    }
}