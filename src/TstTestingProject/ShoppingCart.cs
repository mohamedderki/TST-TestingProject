namespace TstTestingProject;

public sealed class ShoppingCart
{
    private readonly List<CartItem> _items = new();

    public IReadOnlyList<CartItem> Items => _items;

    public void AddItem(string name, decimal unitPrice, int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }

        _items.Add(new CartItem(name, unitPrice, quantity));
    }

    public void RemoveItem(string name)
    {
        var item = FindItemByName(name);

        if (item is not null)
        {
            _items.Remove(item);
        }
    }

    public decimal GetTotal()
    {
        return _items.Sum(item => item.LineTotal);
    }

    private CartItem? FindItemByName(string name)
    {
        return _items.FirstOrDefault(item => item.Name == name);
    }
}