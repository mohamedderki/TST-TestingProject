namespace TstTestingProject;

public sealed class ShoppingCart
{
    private readonly List<CartItem> _items = new();

    public IReadOnlyList<CartItem> Items => _items;

    public void AddItem(string name, decimal unitPrice, int quantity)
    {
        _items.Add(new CartItem(name, unitPrice, quantity));
    }

    public decimal GetTotal()
    {
        return _items.Sum(item => item.UnitPrice * item.Quantity);
    }
}