using OrderFlow.Console.Models;
using OrderFlow.Console.Services;

namespace OrderFlow.Tests;

public class OrderProcessorTests
{
    [Fact]
    public void Filter_PredykatWysokaWartosc_ZwracaTylkoPasujaceZamowienia()
    {
        // Arrange
        var cheapProduct = TestData.CreateProduct(price: 50m);
        var expensiveProduct = TestData.CreateProduct(price: 2000m);
        var orders = new List<Order>
        {
            TestData.CreateOrder(id: 1, items: TestData.CreateItem(cheapProduct, 1)),
            TestData.CreateOrder(id: 2, items: TestData.CreateItem(expensiveProduct, 1))
        };
        var processor = new OrderProcessor(orders);

        // Act
        var result = processor.Filter(OrderProcessor.IsHighValue);

        // Assert
        var resultOrder = Assert.Single(result);
        Assert.Equal(2, resultOrder.Id);
    }

    [Fact]
    public void Filter_PredykatVip_ZwracaTylkoZamowieniaKlientowVip()
    {
        // Arrange
        var vipCustomer = TestData.CreateCustomer(id: 1, isVip: true);
        var regularCustomer = TestData.CreateCustomer(id: 2, isVip: false);
        var product = TestData.CreateProduct();
        var orders = new List<Order>
        {
            TestData.CreateOrder(id: 1, customer: vipCustomer, items: TestData.CreateItem(product, 1)),
            TestData.CreateOrder(id: 2, customer: regularCustomer, items: TestData.CreateItem(product, 1))
        };
        var processor = new OrderProcessor(orders);

        // Act
        var result = processor.Filter(OrderProcessor.BelongsToVip);

        // Assert
        var resultOrder = Assert.Single(result);
        Assert.Equal(1, resultOrder.Id);
    }

    [Fact]
    public void Aggregate_SumTotal_ZwracaSumeWszystkichZamowien()
    {
        // Arrange
        var product = TestData.CreateProduct(price: 100m);
        var orders = new List<Order>
        {
            TestData.CreateOrder(id: 1, items: TestData.CreateItem(product, 2)), // 200
            TestData.CreateOrder(id: 2, items: TestData.CreateItem(product, 3))  // 300
        };
        var processor = new OrderProcessor(orders);

        // Act
        var total = processor.Aggregate(OrderProcessor.SumTotal);

        // Assert
        Assert.Equal(500m, total);
    }

    [Fact]
    public void Project_SelektorNaTotalAmount_ZwracaPoprawneWartosci()
    {
        // Arrange
        var product = TestData.CreateProduct(price: 100m);
        var orders = new List<Order>
        {
            TestData.CreateOrder(id: 1, items: TestData.CreateItem(product, 1)), // 100
            TestData.CreateOrder(id: 2, items: TestData.CreateItem(product, 4))  // 400
        };
        var processor = new OrderProcessor(orders);

        // Act
        var totals = processor.Project(o => o.TotalAmount);

        // Assert
        Assert.Equal(new[] { 100m, 400m }, totals);
    }

    [Fact]
    public void ShowTopN_FiltrSortowanieITopN_WywolujeAkcjeTylkoDlaTopZamowien()
    {
        // Arrange
        var product = TestData.CreateProduct(price: 100m);
        var orders = new List<Order>
        {
            TestData.CreateOrder(id: 1, status: OrderStatus.New, items: TestData.CreateItem(product, 1)),    // 100
            TestData.CreateOrder(id: 2, status: OrderStatus.Cancelled, items: TestData.CreateItem(product, 9)), // odrzucone filtrem
            TestData.CreateOrder(id: 3, status: OrderStatus.New, items: TestData.CreateItem(product, 5)),    // 500
            TestData.CreateOrder(id: 4, status: OrderStatus.New, items: TestData.CreateItem(product, 3))     // 300
        };
        var processor = new OrderProcessor(orders);
        var processedIds = new List<int>();

        // Act
        processor.ShowTopN(
            o => o.Status != OrderStatus.Cancelled,
            o => o.TotalAmount,
            2,
            o => processedIds.Add(o.Id));

        // Assert - top 2 wsrod nie-Cancelled wg kwoty malejaco: #3 (500), #4 (300)
        Assert.Equal(new[] { 3, 4 }, processedIds);
    }
}
