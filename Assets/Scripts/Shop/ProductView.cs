using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class ProductView : MonoBehaviour, IPointerClickHandler
{
    public event Action on_mouse_down;

    public void init(IProduct product)
    {
        Image image = GetComponent<Image>();
        image.sprite = Resources.Load<Sprite>("Sprites/Products/" + product.GetType().Name);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        on_mouse_down?.Invoke();
    }
}