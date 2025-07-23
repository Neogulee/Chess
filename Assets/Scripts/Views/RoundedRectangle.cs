using UnityEngine;
using UnityEngine.UI;


public class RoundedRectangle : MonoBehaviour
{
    [SerializeField]
    private float radius = 0.1f;

    private Image image;
    private RectTransform rect_transform;
    void Awake()
    {
        image = GetComponent<Image>();
        image.material = new Material(image.material);
        rect_transform = GetComponent<RectTransform>();
        update_size();
    }

    public void update_size()
    {
        image.material.SetFloat("_Radius", radius);
        if (rect_transform.rect.width != 0.0f)
            image.material.SetFloat("_Ratio", rect_transform.rect.height / rect_transform.rect.width);
    }
}
