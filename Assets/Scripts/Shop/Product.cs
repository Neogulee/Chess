public interface IProduct
{
    public string name { get; }
    public int price { get; }
    public bool check(IPlayer player);
    public bool use(IPlayer player);
}


public abstract class Product : IProduct
{
    public string name { get; protected set; }
    public int price { get; protected set; }

    public Product(string name, int price)
    {
        this.name = name;
        this.price = price;
    }

    public abstract bool check(IPlayer player);
    public abstract bool use(IPlayer player);
}