using OrderFlow.Console.Models;

namespace OrderFlow.Console.Services;

public static class OrderQueries
{
    // 1) JOIN, method syntax. Łączymy zamówienia z klientami po Id i grupujemy po mieście,
    //    żeby policzyć liczbę zamówień i sumę kwot per miasto. Method syntax, bo łączymy
    //    Join + GroupBy + Select w jeden czytelny łańcuch.
    public static List<(string City, int OrderCount, decimal TotalAmount)> OrdersByCity(
        List<Order> orders, List<Customer> customers)
    {
        return orders
            .Join(customers,
                o => o.Customer.Id,
                c => c.Id,
                (o, c) => new { Order = o, c.City })
            .GroupBy(x => x.City)
            .Select(g => (City: g.Key, OrderCount: g.Count(), TotalAmount: g.Sum(x => x.Order.TotalAmount)))
            .OrderByDescending(x => x.TotalAmount)
            .ToList();
    }

    // 2) Query syntax. Zamówienia z pozycjami, posortowane malejąco wg wartości.
    //    Query syntax wybrany, bo to prosty filtr + sortowanie - czyta się jak zdanie SQL.
    public static List<(int OrderId, int ItemCount, decimal Total)> OrdersBySize(List<Order> orders)
    {
        var result =
            from o in orders
            where o.Items.Count > 0
            orderby o.TotalAmount descending
            select (OrderId: o.Id, ItemCount: o.Items.Count, Total: o.TotalAmount);

        return result.ToList();
    }

    // 3) SelectMany, method syntax. Spłaszczenie Order -> OrderItems -> Product,
    //    żeby dostać płaską listę "co i ile zostało kupione" niezależnie od zamówienia.
    public static List<(int OrderId, string ProductName, int Quantity)> AllPurchasedProducts(List<Order> orders)
    {
        return orders
            .SelectMany(o => o.Items, (o, item) => (OrderId: o.Id, ProductName: item.Product.Name, item.Quantity))
            .ToList();
    }

    // 4) GroupBy + agregacja, method syntax. Średnia i suma wartości sprzedaży per kategoria
    //    produktu - najpierw spłaszczamy do pozycji zamówień, potem grupujemy po kategorii.
    public static List<(string Category, decimal AverageLineValue, decimal TotalLineValue)> AverageValuePerCategory(
        List<Order> orders)
    {
        return orders
            .SelectMany(o => o.Items)
            .GroupBy(i => i.Product.Category)
            .Select(g => (Category: g.Key, AverageLineValue: g.Average(i => i.TotalPrice), TotalLineValue: g.Sum(i => i.TotalPrice)))
            .OrderByDescending(x => x.TotalLineValue)
            .ToList();
    }

    // 5) GroupJoin, method syntax - left join pattern. Każdy klient trafia do wyniku,
    //    nawet jeśli nie ma żadnego zamówienia (w przeciwieństwie do Join, który by go pominął).
    public static List<(string CustomerName, int OrderCount, decimal TotalSpent)> CustomersWithOrders(
        List<Customer> customers, List<Order> orders)
    {
        return customers
            .GroupJoin(orders,
                c => c.Id,
                o => o.Customer.Id,
                (c, custOrders) => (CustomerName: c.Name, OrderCount: custOrders.Count(), TotalSpent: custOrders.Sum(o => o.TotalAmount)))
            .ToList();
    }

    // 6) Mixed syntax. Query syntax do pogrupowania zamówień po kliencie (czytelne grupowanie),
    //    method syntax (GroupBy + OrderByDescending + FirstOrDefault) do wyznaczenia
    //    najczęściej kupowanej kategorii w obrębie grupy - "let" by tu nic nie uprościł.
    public static List<(string CustomerName, string FavoriteCategory)> FavoriteCategoryPerCustomer(List<Order> orders)
    {
        var grouped =
            from o in orders
            group o by o.Customer into customerGroup
            select customerGroup;

        return grouped
            .Select(g =>
            {
                var favoriteCategory = g
                    .SelectMany(o => o.Items)
                    .GroupBy(i => i.Product.Category)
                    .OrderByDescending(cg => cg.Sum(i => i.Quantity))
                    .Select(cg => cg.Key)
                    .FirstOrDefault() ?? "brak danych";

                return (CustomerName: g.Key.Name, FavoriteCategory: favoriteCategory);
            })
            .ToList();
    }
}
