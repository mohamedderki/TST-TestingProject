namespace TstTestingProject;

public sealed class CartItem
{
    public CartItem(string name, decimal unitPrice, int quantity)
    {
        Name = name;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    public string Name { get; }

    public decimal UnitPrice { get; }

    public int Quantity { get; }
}