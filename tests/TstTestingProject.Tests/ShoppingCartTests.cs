using TstTestingProject;

namespace TstTestingProject.Tests;

public class ShoppingCartTests
{
    [Fact]
    public void AddItem_WithValidItem_AddsItemToCart()
    {
        var cart = new ShoppingCart();

        cart.AddItem("Book", 10m, 2);

        Assert.Single(cart.Items);

        var item = cart.Items[0];

        Assert.Equal("Book", item.Name);
        Assert.Equal(10m, item.UnitPrice);
        Assert.Equal(2, item.Quantity);
    }
}