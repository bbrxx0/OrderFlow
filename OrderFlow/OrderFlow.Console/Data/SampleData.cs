using OrderFlow.Console.Models;

namespace OrderFlow.Console.Data;

public static class SampleData
{
    public static List<Product> Products = new()
    {
        new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 4000 },
        new Product { Id = 2, Name = "Mouse", Category = "Electronics", Price = 100 },
        new Product { Id = 3, Name = "Desk", Category = "Furniture", Price = 800 },
        new Product { Id = 4, Name = "Chair", Category = "Furniture", Price = 500 },
        new Product { Id = 5, Name = "Headphones", Category = "Electronics", Price = 300 },
        new Product { Id = 6, Name = "Notebook (papierowy)", Category = "Books", Price = 25 }
    };

    public static List<Customer> Customers = new()
    {
        new Customer { Id = 1, Name = "Jan Kowalski", City = "Warszawa", IsVip = false },
        new Customer { Id = 2, Name = "Anna Nowak", City = "Krakow", IsVip = true },
        new Customer { Id = 3, Name = "Piotr Zielinski", City = "Warszawa", IsVip = false },
        new Customer { Id = 4, Name = "Katarzyna Wisniewska", City = "Wroclaw", IsVip = false }
    };

    public static List<Order> Orders = new()
    {
        new Order
        {
            Id = 1,
            CustomerId = Customers[0].Id,
            Customer = Customers[0],
            OrderDate = DateTime.Now.AddDays(-2),
            Status = OrderStatus.New,
            Items = new List<OrderItem>
            {
                new OrderItem { Product = Products[0], Quantity = 1, UnitPrice = Products[0].Price },
                new OrderItem { Product = Products[1], Quantity = 2, UnitPrice = Products[1].Price }
            }
        },
        new Order
        {
            Id = 2,
            CustomerId = Customers[1].Id,
            Customer = Customers[1],
            OrderDate = DateTime.Now.AddDays(-1),
            Status = OrderStatus.Completed,
            Items = new List<OrderItem>
            {
                new OrderItem { Product = Products[2], Quantity = 1, UnitPrice = Products[2].Price }
            }
        },
        new Order
        {
            Id = 3,
            CustomerId = Customers[2].Id,
            Customer = Customers[2],
            OrderDate = DateTime.Now,
            Status = OrderStatus.Processing,
            Items = new List<OrderItem>
            {
                new OrderItem { Product = Products[3], Quantity = 4, UnitPrice = Products[3].Price },
                new OrderItem { Product = Products[5], Quantity = 2, UnitPrice = Products[5].Price }
            }
        },
        new Order
        {
            Id = 4,
            CustomerId = Customers[1].Id,
            Customer = Customers[1],
            OrderDate = DateTime.Now.AddDays(-3),
            Status = OrderStatus.Validated,
            Items = new List<OrderItem>
            {
                new OrderItem { Product = Products[4], Quantity = 3, UnitPrice = Products[4].Price }
            }
        },
        new Order
        {
            Id = 5,
            CustomerId = Customers[3].Id,
            Customer = Customers[3],
            OrderDate = DateTime.Now.AddDays(-5),
            Status = OrderStatus.Cancelled,
            Items = new List<OrderItem>()
        },
        new Order
        {
            Id = 6,
            CustomerId = Customers[0].Id,
            Customer = Customers[0],
            OrderDate = DateTime.Now.AddDays(1), // przyszłość
            Status = OrderStatus.New,
            Items = new List<OrderItem>
            {
                new OrderItem { Product = Products[1], Quantity = -2, UnitPrice = Products[1].Price } // błąd
            }
        }
    };
}
