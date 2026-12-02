using System;
using System.Collections.Generic;


public interface IItemShop
{
    public event Action<IProduct> on_product_removed;
    public IReadOnlyList<IProduct> get_products();
    public bool can_buy(IProduct product);
    public bool buy(IProduct product);
}


public class ItemShop : IItemShop
{
    public event Action<IProduct> on_product_removed;
    private readonly List<IProduct> products = new();
    private readonly IPlayer player;
    private readonly IInventory inventory;

    public ItemShop(IPlayer player, IInventory inventory)
    {
        this.player = player;
        this.inventory = inventory;
        products.Add(new Heart());
    }

    public IReadOnlyList<IProduct> get_products()
    {
        return products;
    }

    public bool can_buy(IProduct product)
    {
        return products.Contains(product)
                && product.price <= inventory.balance
                && product.check(player);
    }

    public bool buy(IProduct product)
    {
        if (!can_buy(product) || !product.use(player))
            return false;

        inventory.balance -= product.price;
        products.Remove(product);
        on_product_removed?.Invoke(product);
        return true;
    }
}
