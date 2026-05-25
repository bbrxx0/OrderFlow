using Moq;
using OrderFlow.Console.Services;

namespace OrderFlow.Tests;

// W odroznieniu od CurrencyServiceTests (mock HttpMessageHandler dla klasy uzywajacej HTTP),
// tutaj mockujemy zwykla zaleznosc ICurrencyService przez Moq.
public class OrderCurrencyConverterTests
{
    [Fact]
    public async Task ConvertOrderTotalAsync_WywolujeConvertZTotalAmountZamowienia()
    {
        // Arrange
        var product = TestData.CreateProduct(price: 100m);
        var order = TestData.CreateOrder(items: TestData.CreateItem(product, 3)); // TotalAmount = 300

        var currencyServiceMock = new Mock<ICurrencyService>();
        currencyServiceMock
            .Setup(s => s.ConvertAsync(It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(75m);

        var converter = new OrderCurrencyConverter(currencyServiceMock.Object);

        // Act
        await converter.ConvertOrderTotalAsync(order, "USD");

        // Assert
        currencyServiceMock.Verify(s => s.ConvertAsync(300m, "PLN", "USD"), Times.Once);
    }

    [Fact]
    public async Task ConvertOrderTotalAsync_ZwracaWynikZCurrencyService()
    {
        // Arrange
        var product = TestData.CreateProduct(price: 200m);
        var order = TestData.CreateOrder(items: TestData.CreateItem(product, 1)); // TotalAmount = 200

        var currencyServiceMock = new Mock<ICurrencyService>();
        currencyServiceMock
            .Setup(s => s.ConvertAsync(200m, "PLN", "EUR"))
            .ReturnsAsync(46.5m);

        var converter = new OrderCurrencyConverter(currencyServiceMock.Object);

        // Act
        var result = await converter.ConvertOrderTotalAsync(order, "EUR");

        // Assert
        Assert.Equal(46.5m, result);
    }
}
