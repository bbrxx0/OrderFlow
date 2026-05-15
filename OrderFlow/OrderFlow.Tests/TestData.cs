using OrderFlow.Console.Models;

namespace OrderFlow.Tests;

internal static class TestData
{
    public static Customer CreateCustomer(int id = 1, string name = "Test Customer", bool isVip = false, string city = "Warszawa")
        => new() { Id = id, Name = name, City = city, IsVip = isVip };

    public static Product CreateProduct(int id = 1, string name = "Test Product", decimal price = 100m)
        => new() { Id = id, Name = name, Category = "Test", Price = price };

    public static OrderItem CreateItem(Product product, int quantity)
        => new() { Product = product, ProductId = product.Id, Quantity = quantity, UnitPrice = product.Price };

    public static Order CreateOrder(
        int id = 1,
        Customer? customer = null,
        DateTime? orderDate = null,
        OrderStatus status = OrderStatus.New,
        params OrderItem[] items)
    {
        var resolvedCustomer = customer ?? CreateCustomer();
        return new Order
        {
            Id = id,
            CustomerId = resolvedCustomer.Id,
            Customer = resolvedCustomer,
            OrderDate = orderDate ?? DateTime.Now,
            Status = status,
            Items = items.ToList()
        };
    }
}
