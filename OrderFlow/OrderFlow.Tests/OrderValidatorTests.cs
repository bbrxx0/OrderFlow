using OrderFlow.Console.Models;
using OrderFlow.Console.Services;

namespace OrderFlow.Tests;

public class OrderValidatorTests
{
    // --- Named methods (mechanizm 1: delegat ValidationRule) ---

    [Fact]
    public void HasItems_OrderBezPozycji_ZwracaFalse()
    {
        // Arrange
        var order = TestData.CreateOrder();

        // Act
        var result = OrderValidator.HasItems(order, out var errorMessage);

        // Assert
        Assert.False(result);
        Assert.NotEmpty(errorMessage);
    }

    [Fact]
    public void HasItems_OrderZPozycjami_ZwracaTrue()
    {
        // Arrange
        var product = TestData.CreateProduct();
        var order = TestData.CreateOrder(items: TestData.CreateItem(product, 1));

        // Act
        var result = OrderValidator.HasItems(order, out var errorMessage);

        // Assert
        Assert.True(result);
        Assert.Empty(errorMessage);
    }

    [Fact]
    public void AmountWithinLimit_KwotaPowyzejLimitu_ZwracaFalse()
    {
        // Arrange
        var product = TestData.CreateProduct(price: 20000m);
        var order = TestData.CreateOrder(items: TestData.CreateItem(product, 1));

        // Act
        var result = OrderValidator.AmountWithinLimit(order, out var errorMessage);

        // Assert
        Assert.False(result);
        Assert.Contains("limit", errorMessage);
    }

    [Fact]
    public void AmountWithinLimit_KwotaPonizejLimitu_ZwracaTrue()
    {
        // Arrange
        var product = TestData.CreateProduct(price: 500m);
        var order = TestData.CreateOrder(items: TestData.CreateItem(product, 1));

        // Act
        var result = OrderValidator.AmountWithinLimit(order, out var errorMessage);

        // Assert
        Assert.True(result);
        Assert.Empty(errorMessage);
    }

    [Fact]
    public void QuantitiesPositive_UjemnaIlosc_ZwracaFalse()
    {
        // Arrange
        var product = TestData.CreateProduct();
        var order = TestData.CreateOrder(items: TestData.CreateItem(product, -2));

        // Act
        var result = OrderValidator.QuantitiesPositive(order, out var errorMessage);

        // Assert
        Assert.False(result);
        Assert.NotEmpty(errorMessage);
    }

    [Fact]
    public void QuantitiesPositive_WszystkieIloscDodatnie_ZwracaTrue()
    {
        // Arrange
        var product = TestData.CreateProduct();
        var order = TestData.CreateOrder(items: TestData.CreateItem(product, 3));

        // Act
        var result = OrderValidator.QuantitiesPositive(order, out var errorMessage);

        // Assert
        Assert.True(result);
        Assert.Empty(errorMessage);
    }

    // --- Func<Order, bool> + lambdy (mechanizm 2) ---

    [Fact]
    public void ValidateAll_DataZPrzyszlosci_ZawieraBladDaty()
    {
        // Arrange
        var product = TestData.CreateProduct();
        var order = TestData.CreateOrder(
            orderDate: DateTime.Now.AddDays(1),
            items: TestData.CreateItem(product, 1));

        // Act
        var errors = OrderValidator.ValidateAll(order);

        // Assert
        Assert.Contains(errors, e => e.Contains("przyszlosci"));
    }

    [Fact]
    public void ValidateAll_StatusCancelled_ZawieraBladStatusu()
    {
        // Arrange
        var product = TestData.CreateProduct();
        var order = TestData.CreateOrder(
            status: OrderStatus.Cancelled,
            items: TestData.CreateItem(product, 1));

        // Act
        var errors = OrderValidator.ValidateAll(order);

        // Assert
        Assert.Contains(errors, e => e.Contains("anulowane"));
    }

    // --- ValidateAll - oba mechanizmy razem ---

    [Fact]
    public void ValidateAll_PoprawneZamowienie_NieZwracaBledow()
    {
        // Arrange
        var product = TestData.CreateProduct(price: 100m);
        var order = TestData.CreateOrder(
            orderDate: DateTime.Now.AddDays(-1),
            status: OrderStatus.New,
            items: TestData.CreateItem(product, 2));

        // Act
        var errors = OrderValidator.ValidateAll(order);

        // Assert
        Assert.Empty(errors);
    }

    [Fact]
    public void ValidateAll_ZamowienieLamiaceKilkaRegul_ZwracaWieleBledow()
    {
        // Arrange - brak pozycji, data z przyszlosci, status Cancelled - lamie reguly z obu mechanizmow naraz
        var order = TestData.CreateOrder(
            orderDate: DateTime.Now.AddDays(2),
            status: OrderStatus.Cancelled);

        // Act
        var errors = OrderValidator.ValidateAll(order);

        // Assert
        Assert.True(errors.Count >= 3);
        Assert.Contains(errors, e => e.Contains("pozycji"));
        Assert.Contains(errors, e => e.Contains("przyszlosci"));
        Assert.Contains(errors, e => e.Contains("anulowane"));
    }

    [Theory]
    [InlineData(OrderStatus.New, true)]
    [InlineData(OrderStatus.Validated, true)]
    [InlineData(OrderStatus.Processing, true)]
    [InlineData(OrderStatus.Completed, true)]
    [InlineData(OrderStatus.Cancelled, false)]
    public void ValidateAll_RoznyStatusZPoprawnymiPozycjami_ZgodneZOczekiwanaWalidnoscia(
        OrderStatus status, bool expectedValid)
    {
        // Arrange
        var product = TestData.CreateProduct(price: 100m);
        var order = TestData.CreateOrder(
            orderDate: DateTime.Now.AddDays(-1),
            status: status,
            items: TestData.CreateItem(product, 1));

        // Act
        var errors = OrderValidator.ValidateAll(order);

        // Assert
        Assert.Equal(expectedValid, errors.Count == 0);
    }
}
