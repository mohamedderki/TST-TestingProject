namespace TstTestingProject;

public sealed record CartItem(
    string Name,
    decimal UnitPrice,
    int Quantity)
{
    public decimal LineTotal => UnitPrice * Quantity;
}