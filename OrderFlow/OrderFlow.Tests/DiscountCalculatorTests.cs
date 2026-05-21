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

    [Fact]
    public void CalculateDiscount_KlientVipZamowieniePowyzej5000_LaczyTrzyRabaty()
    {
        // Arrange
        var calculator = new DiscountCalculator();
        var customer = TestData.CreateCustomer(isVip: true);

        // Act
        var discount = calculator.CalculateDiscount(customer, 6000m);

        // Assert
        Assert.Equal(1200m, discount); // 10% (VIP) + 5% (>1000) + 5% (VIP > 5000) = 20% z 6000
    }

    [Theory]
    [InlineData(0.20, 0.20)]
    [InlineData(0.25, 0.25)]
    [InlineData(0.30, 0.25)]
    public void Cap_StawkaRabatu_NigdyNiePrzekraczaMaksimum(double rawRate, double expectedRate)
    {
        // Arrange
        var rate = (decimal)rawRate;

        // Act
        var capped = DiscountCalculator.Cap(rate);

        // Assert
        Assert.Equal((decimal)expectedRate, capped);
    }

    [Fact]
    public void CalculateDiscount_KwotaDokladnieNaProgu1000_NieDoliczaBonusu()
    {
        // Arrange - "powyzej 1000 zl" oznacza scisle wieksza, wiec dokladnie 1000 nie kwalifikuje sie do bonusu
        var calculator = new DiscountCalculator();
        var customer = TestData.CreateCustomer(isVip: false);

        // Act
        var discount = calculator.CalculateDiscount(customer, 1000m);

        // Assert
        Assert.Equal(0m, discount);
    }

    [Fact]
    public void CalculateDiscount_VipDokladnieNaProgu5000_NieDoliczaDodatkowegoBonusu()
    {
        // Arrange
        var calculator = new DiscountCalculator();
        var customer = TestData.CreateCustomer(isVip: true);

        // Act
        var discount = calculator.CalculateDiscount(customer, 5000m);

        // Assert
        Assert.Equal(750m, discount); // 10% (VIP) + 5% (>1000) = 15% z 5000, bez dodatkowego bonusu VIP>5000
    }
}
