using OrderFlow.Console.Data;

Console.WriteLine("=== TEST DANYCH ===");

Console.WriteLine("\nProdukty:");
foreach (var p in SampleData.Products)
{
    Console.WriteLine($"{p.Name} | {p.Category} | {p.Price} zł");
}

Console.WriteLine("\nKlienci:");
foreach (var c in SampleData.Customers)
{
    Console.WriteLine($"{c.Name} | VIP: {c.IsVip}");
}

Console.WriteLine("\nZamówienia:");
foreach (var o in SampleData.Orders)
{
    Console.WriteLine($"\nZamówienie #{o.Id}");
    Console.WriteLine($"Klient: {o.Customer.Name}");
    Console.WriteLine($"Status: {o.Status}");
    Console.WriteLine($"Data: {o.OrderDate}");

    foreach (var item in o.Items)
    {
        Console.WriteLine($" - {item.Product.Name} x{item.Quantity} = {item.TotalPrice} zł");
    }

    Console.WriteLine($"SUMA: {o.TotalAmount} zł");
}