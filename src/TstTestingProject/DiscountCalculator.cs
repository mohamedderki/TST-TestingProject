namespace TstTestingProject;

public sealed class DiscountCalculator
{
    public decimal ApplyDiscount(decimal price, decimal discountPercent)
    {
        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Price must not be negative.");
        }

        if (discountPercent < 0 || discountPercent > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(discountPercent), "Discount percent must be between 0 and 100.");
        }

        return price - (price * discountPercent / 100m);
    }
}