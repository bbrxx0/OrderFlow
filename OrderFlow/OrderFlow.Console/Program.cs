using OrderFlow.Console.Data;

Console.WriteLine("=== TEST DANYCH ===");

Console.WriteLine("\nProdukty:");
foreach (var p in SampleData.Products)
{
    Console.WriteLine($"{p.Name} | {p.Category} | {p.Price} zl");
}

Console.WriteLine("\nKlienci:");
foreach (var c in SampleData.Customers)
{
    Console.WriteLine($"{c.Name} | {c.City} | VIP: {c.IsVip}");
}

Console.WriteLine("\nZamowienia:");
foreach (var o in SampleData.Orders)
{
    Console.WriteLine($"\nZamowienie #{o.Id}");
    Console.WriteLine($"Klient: {o.Customer.Name}");
    Console.WriteLine($"Status: {o.Status}");
    Console.WriteLine($"Data: {o.OrderDate}");

    foreach (var item in o.Items)
    {
        Console.WriteLine($" - {item.Product.Name} x{item.Quantity} = {item.TotalPrice} zl");
    }

    Console.WriteLine($"SUMA: {o.TotalAmount} zl");
}
