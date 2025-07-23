using UnityEngine;
using UnityEngine.UI;


public class LayoutResizer : MonoBehaviour
{
    [SerializeField]
    private RoundedRectangle rounded_rectangle;

    private GridLayoutGroup layout_group;
    private RectTransform rect_transform;

    void Awake()
    {
        layout_group = GetComponent<GridLayoutGroup>();
        rect_transform = GetComponent<RectTransform>();
    }

    public void resize()
    {
        int row = (transform.childCount - 1) / layout_group.constraintCount + 1;
        float height = layout_group.cellSize.y * row + layout_group.spacing.y * (row - 1);
        rect_transform.sizeDelta = new Vector2(0, height);
        rect_transform.anchoredPosition = Vector2.zero;
        rounded_rectangle?.update_size();
        // Invoke("update_rectangle", 0.01f);
    }

    private void update_rectangle()
    {
        
    }
}
