namespace TstTestingProject;

public interface IShippingApi
{
    Task<decimal> GetShippingCostAsync(
        string countryCode,
        decimal cartTotal,
        CancellationToken cancellationToken = default);
}