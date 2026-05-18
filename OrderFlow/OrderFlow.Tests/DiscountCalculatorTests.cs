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

    [Fact]
    public void CalculateDiscount_KlientVip_ZwracaDziesiecProcentKwoty()
    {
        // Arrange
        var calculator = new DiscountCalculator();
        var customer = TestData.CreateCustomer(isVip: true);

        // Act
        var discount = calculator.CalculateDiscount(customer, 500m);

        // Assert
        Assert.Equal(50m, discount); // 10% z 500
    }

    [Fact]
    public void CalculateDiscount_KlientStandardowyZamowieniePowyzej1000_DoliczaPiecProcent()
    {
        // Arrange
        var calculator = new DiscountCalculator();
        var customer = TestData.CreateCustomer(isVip: false);

        // Act
        var discount = calculator.CalculateDiscount(customer, 1500m);

        // Assert
        Assert.Equal(75m, discount); // 5% z 1500
    }
}
