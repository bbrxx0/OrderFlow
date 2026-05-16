using OrderFlow.Console.Services;

namespace OrderFlow.Tests;

public class DiscountCalculatorTests
{
    [Fact]
    public void CalculateDiscount_KlientStandardowyMalaKwota_ZwracaZero()
    {
        // Arrange
        var calculator = new DiscountCalculator();
        var customer = TestData.CreateCustomer(isVip: false);

        // Act
        var discount = calculator.CalculateDiscount(customer, 500m);

        // Assert
        Assert.Equal(0m, discount);
    }
}
