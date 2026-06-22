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

    [Fact]
    public void GetTotal_WithMultipleItems_ReturnsTotalPrice()
    {
        var cart = new ShoppingCart();

        cart.AddItem("Book", 10m, 2);
        cart.AddItem("Pen", 2.5m, 4);

        var result = cart.GetTotal();

        Assert.Equal(30m, result);
    }
    [Fact]
    public void RemoveItem_WithExistingItem_RemovesItemFromCart()
    {
        var cart = new ShoppingCart();

        cart.AddItem("Book", 10m, 2);
        cart.AddItem("Pen", 2.5m, 4);

        cart.RemoveItem("Book");

        Assert.Single(cart.Items);
        Assert.Equal("Pen", cart.Items[0].Name);
    }

    [Fact]
    public void AddItem_WithZeroQuantity_ThrowsException()
    {
        var cart = new ShoppingCart();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            cart.AddItem("Book", 10m, 0));
    }
}