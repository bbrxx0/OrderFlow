using Microsoft.EntityFrameworkCore;
using OrderFlow.Console.Models;

namespace OrderFlow.Console.Persistence;

public record CustomerRevenue(int CustomerId, string CustomerName, decimal TotalRevenue);

public record CityAverage(string City, decimal AverageOrderValue);

// Wszystkie metody zwracaja IQueryable - zapytanie sklada sie po stronie SQL,
// a wykonuje sie dopiero przy materializacji (ToListAsync/FirstAsync itp.) w wywolujacym kodzie.
public static class DbQueries
{
    // 1) Zamowienia klientow VIP o kwocie powyzej progu (Include + warunek na sumie pozycji).
    public static IQueryable<Order> VipOrdersAboveThreshold(OrderFlowContext db, decimal threshold)
    {
        return db.Orders
            .Include(o => o.Customer)
            .Include(o => o.Items)
            .Where(o => o.Customer.IsVip && o.Items.Sum(i => i.UnitPrice * i.Quantity) > threshold);
    }

    // 2) Ranking klientow wg lacznej wartosci zamowien (GroupBy przez nawigacje + Sum + OrderByDescending).
    // Agregacja (Sum) liczy sie po stronie SQL przez IQueryable - ToListAsync materializuje tylko
    // wynik per-klient (kilka wierszy). Samego OrderByDescending nie da sie tu wykonac w SQLite:
    // provider Microsoft.EntityFrameworkCore.Sqlite nie wspiera ORDER BY na kolumnach decimal
    // (rzuca NotSupportedException), wiec sortowanie malej, juz zagregowanej listy robimy w pamieci.
    public static async Task<List<CustomerRevenue>> CustomerRanking(OrderFlowContext db)
    {
        var aggregated = await db.Customers
            .Select(c => new
            {
                c.Id,
                c.Name,
                Total = c.Orders.SelectMany(o => o.Items).Sum(i => (decimal?)(i.UnitPrice * i.Quantity)) ?? 0m
            })
            .ToListAsync();

        return aggregated
            .OrderByDescending(x => x.Total)
            .Select(x => new CustomerRevenue(x.Id, x.Name, x.Total))
            .ToList();
    }

    // 3) Srednia wartosc zamowienia per miasto klienta (join przez nawigacje + GroupBy + Average).
    public static IQueryable<CityAverage> AverageOrderValuePerCity(OrderFlowContext db)
    {
        return db.Orders
            .Select(o => new { o.Customer.City, Total = o.Items.Sum(i => i.UnitPrice * i.Quantity) })
            .GroupBy(x => x.City)
            .Select(g => new CityAverage(g.Key, g.Average(x => x.Total)));
    }

    // 4) Produkty, ktore nigdy nie zostaly zamowione (anti-join).
    public static IQueryable<Product> NeverOrderedProducts(OrderFlowContext db)
    {
        return db.Products.Where(p => !p.OrderItems.Any());
    }

    // 5) Dynamicznie budowane zapytanie - opcjonalny filtr statusu i minimalnej kwoty.
    public static IQueryable<Order> SearchOrders(OrderFlowContext db, OrderStatus? status, decimal? minAmount)
    {
        IQueryable<Order> query = db.Orders.Include(o => o.Customer).Include(o => o.Items);

        if (status is not null)
        {
            query = query.Where(o => o.Status == status);
        }

        if (minAmount is not null)
        {
            query = query.Where(o => o.Items.Sum(i => i.UnitPrice * i.Quantity) >= minAmount);
        }

        return query;
    }
}
