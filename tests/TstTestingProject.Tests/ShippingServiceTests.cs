using Moq;
using TstTestingProject;

namespace TstTestingProject.Tests;

public class ShippingServiceTests
{
    [Fact]
    public async Task CalculateTotalWithShippingAsync_WithMockedShippingApi_ReturnsCartTotalPlusShipping()
    {
        var cart = new ShoppingCart();
        cart.AddItem("Book", 10m, 2);

        var shippingApiMock = new Mock<IShippingApi>();

        shippingApiMock
            .Setup(api => api.GetShippingCostAsync("DE", 20m, It.IsAny<CancellationToken>()))
            .ReturnsAsync(4.99m);

        var service = new ShippingService(shippingApiMock.Object);

        var result = await service.CalculateTotalWithShippingAsync(cart, "DE");

        Assert.Equal(24.99m, result);

        shippingApiMock.Verify(
            api => api.GetShippingCostAsync("DE", 20m, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}