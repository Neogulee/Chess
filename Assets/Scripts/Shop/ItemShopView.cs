using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class ItemShopView : MonoBehaviour
{
    [SerializeField]
    private GameObject price_prefab, product_prefab;
    private GridPositioner positioner;
    private IItemShop shop = null;
    private readonly Dictionary<IProduct, GameObject> product_objects = new();

    // Start runs after every Awake, so the positioner has read its bounds by now.
    void Start()
    {
        positioner = GetComponent<GridPositioner>();
        init(new ItemShop(Locator.player, Locator.inventory));
    }

    public void init(IItemShop shop)
    {
        this.shop = shop;
        shop.on_product_removed += on_product_removed;
        
        var products = shop.get_products();
        positioner.count = new(products.Count, 1);
        for (int i = 0; i < products.Count; i++)
            create(i, products[i]);
    }

    public void create(int idx, IProduct product)
    {
        GameObject product_object = Instantiate(product_prefab);
        var view = product_object.GetComponent<ProductView>();
        var temp = product;
        view.on_mouse_down += () => on_mouse_down(temp);
        view.init(product);

        GameObject price_object = Instantiate(price_prefab, product_object.transform);
        price_object.GetComponent<TextMeshProUGUI>().text = product.price.ToString();
        product_object.transform.SetParent(transform, false);
        product_object.transform.localPosition = positioner.get_pos(idx);
        product_objects[product] = product_object;
    }

    private void on_product_removed(IProduct product)
    {
        if (product_objects.Remove(product, out GameObject target))
            Destroy(target);
    }

    private void on_mouse_down(IProduct product)
    {
        shop.buy(product);
    }
}