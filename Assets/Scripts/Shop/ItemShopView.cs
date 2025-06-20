using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;


public class ItemShopView : MonoBehaviour
{
    [SerializeField]
    private GameObject price_prefab, product_prefab;
    private GridPositioner positioner;
    private IItemShop shop = null;
    private Dictionary<IProduct, GameObject> product_objects = new();

    void Awake()
    {
        positioner = GetComponent<GridPositioner>();
        init(new ItemShop());
    }

    public void init(IItemShop shop)
    {
        this.shop = shop;
        shop.on_product_removed += on_product_removed;
        
        var products = shop.get_products();
        positioner.count = new(products.Count, 1);
        for (int i = 0; i < products.Count(); i++)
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
        product_object.transform.SetParent(transform);
        product_object.transform.localPosition = positioner.get_pos(idx);
        product_objects[product] = product_object;
    }

    private void on_product_removed(IProduct product)
    {
        GameObject target = product_objects[product];
        product_objects.Remove(product);
        Destroy(target);
    }

    private void on_mouse_down(IProduct product)
    {
        if (shop.check(product))
            shop.buy(product);
    }
}