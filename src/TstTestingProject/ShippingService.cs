namespace TstTestingProject;

public sealed class ShippingService
{
    private readonly IShippingApi _shippingApi;

    public ShippingService(IShippingApi shippingApi)
    {
        _shippingApi = shippingApi;
    }

    public async Task<decimal> CalculateTotalWithShippingAsync(
        ShoppingCart cart,
        string countryCode,
        CancellationToken cancellationToken = default)
    {
        var cartTotal = cart.GetTotal();

        var shippingCost = await _shippingApi.GetShippingCostAsync(
            countryCode,
            cartTotal,
            cancellationToken);

        return cartTotal + shippingCost;
    }
}