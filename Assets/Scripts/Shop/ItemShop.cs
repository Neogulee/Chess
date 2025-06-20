using System;
using System.Collections.Generic;


public interface IItemShop
{
    public event Action<IProduct> on_product_removed;
    public List<IProduct> get_products();
    public bool check(IProduct product);
    public bool buy(IProduct product);
}


public class ItemShop : IItemShop
{
    public event Action<IProduct> on_product_removed;
    public List<IProduct> products = new();

    private IPlayer player;

    public ItemShop()
    {
        player = Locator.player;
        products.Add(new Heart());
    }

    public List<IProduct> get_products()
    {
        return products;
    }

    public bool check(IProduct product)
    {
        return product.check(player);
    }

    public bool buy(IProduct product)
    {
        IInventory inventory = Locator.inventory;

        if (!check(product) && product.price <= inventory.balance)
            return false;

        inventory.balance -= product.price;
        product.use(player);
        products.Remove(product);
        on_product_removed?.Invoke(product);
        return true;
    }
}