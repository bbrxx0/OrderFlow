using Microsoft.EntityFrameworkCore;
using OrderFlow.Console.Models;

namespace OrderFlow.Console.Persistence;

public class DatabaseSeeder
{
    public async Task SeedAsync(OrderFlowContext db)
    {
        if (await db.Customers.AnyAsync() || await db.Products.AnyAsync())
        {
            System.Console.WriteLine("  [SEED] Baza juz zawiera dane - pomijam seeding.");
            return;
        }

        var products = new List<Product>
        {
            new() { Name = "Laptop", Category = "Electronics", Price = 4000, Stock = 15 },
            new() { Name = "Mouse", Category = "Electronics", Price = 100, Stock = 50 },
            new() { Name = "Desk", Category = "Furniture", Price = 800, Stock = 10 },
            new() { Name = "Chair", Category = "Furniture", Price = 500, Stock = 20 },
            new() { Name = "Headphones", Category = "Electronics", Price = 300, Stock = 25 },
            new() { Name = "Notebook (papierowy)", Category = "Books", Price = 25, Stock = 3 } // celowo niski stan - demo rollbacku w Lab4 Zadanie3
        };

        var customers = new List<Customer>
        {
            new() { Name = "Jan Kowalski", City = "Warszawa", Email = "jan.kowalski@example.com", IsVip = false },
            new() { Name = "Anna Nowak", City = "Krakow", Email = "anna.nowak@example.com", IsVip = true },
            new() { Name = "Piotr Zielinski", City = "Warszawa", Email = null, IsVip = false },
            new() { Name = "Katarzyna Wisniewska", City = "Wroclaw", Email = "k.wisniewska@example.com", IsVip = false }
        };

        await db.Products.AddRangeAsync(products);
        await db.Customers.AddRangeAsync(customers);
        await db.SaveChangesAsync(); // produkty i klienci dostaja Id z bazy - dopiero teraz mozna budowac zamowienia

        var orders = new List<Order>
        {
            BuildOrder(customers[0], DateTime.Now.AddDays(-2), OrderStatus.New,
                (products[0], 1), (products[1], 2)),
            BuildOrder(customers[1], DateTime.Now.AddDays(-1), OrderStatus.Completed,
                (products[2], 1)),
            BuildOrder(customers[2], DateTime.Now, OrderStatus.Processing,
                (products[3], 4), (products[5], 2)),
            BuildOrder(customers[1], DateTime.Now.AddDays(-3), OrderStatus.Validated,
                (products[4], 3)),
            BuildOrder(customers[3], DateTime.Now.AddDays(-5), OrderStatus.Cancelled),
            BuildOrder(customers[0], DateTime.Now.AddDays(-4), OrderStatus.New,
                (products[1], 1))
        };

        await db.Orders.AddRangeAsync(orders);
        await db.SaveChangesAsync();

        System.Console.WriteLine($"  [SEED] Zapisano {products.Count} produktow, {customers.Count} klientow, {orders.Count} zamowien.");
    }

    private static Order BuildOrder(
        Customer customer,
        DateTime date,
        OrderStatus status,
        params (Product Product, int Quantity)[] items)
    {
        return new Order
        {
            CustomerId = customer.Id,
            Customer = customer,
            OrderDate = date,
            Status = status,
            Items = items.Select(i => new OrderItem
            {
                ProductId = i.Product.Id,
                Product = i.Product,
                Quantity = i.Quantity,
                UnitPrice = i.Product.Price
            }).ToList()
        };
    }
}
