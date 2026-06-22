using TstTestingProject;

namespace TstTestingProject.Tests;

public class DiscountCalculatorTests
{
    [Fact]
    public void ApplyDiscount_WithValidDiscount_ReturnsReducedPrice()
    {
        var calculator = new DiscountCalculator();

        var result = calculator.ApplyDiscount(100m, 10m);

        Assert.Equal(90m, result);
    }

    [Fact]
    public void ApplyDiscount_WithZeroDiscount_ReturnsOriginalPrice()
    {
        var calculator = new DiscountCalculator();

        var result = calculator.ApplyDiscount(100m, 0m);

        Assert.Equal(100m, result);
    }

    [Fact]
    public void ApplyDiscount_WithNegativePrice_ThrowsException()
    {
        var calculator = new DiscountCalculator();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            calculator.ApplyDiscount(-10m, 10m));
    }


}