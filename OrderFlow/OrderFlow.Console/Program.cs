using OrderFlow.Console.Data;
using OrderFlow.Console.Services;

// ============================================================
// Zadanie 1 - Model domenowy i dane testowe
// ============================================================
Console.WriteLine("========== ZADANIE 1: Dane testowe ==========");

Console.WriteLine("\nProdukty:");
foreach (var p in SampleData.Products)
{
    Console.WriteLine($"  {p.Name} | {p.Category} | {p.Price} zl");
}

Console.WriteLine("\nKlienci:");
foreach (var c in SampleData.Customers)
{
    Console.WriteLine($"  {c.Name} | {c.City} | VIP: {c.IsVip}");
}

Console.WriteLine("\nZamowienia:");
foreach (var o in SampleData.Orders)
{
    Console.WriteLine($"\n  Zamowienie #{o.Id} | Klient: {o.Customer.Name} | Status: {o.Status} | Data: {o.OrderDate:yyyy-MM-dd}");
    foreach (var item in o.Items)
    {
        Console.WriteLine($"    - {item.Product.Name} x{item.Quantity} = {item.TotalPrice} zl");
    }
    Console.WriteLine($"    SUMA: {o.TotalAmount} zl");
}

// ============================================================
// Zadanie 2 - Delegaty i walidacja zamówień
// ============================================================
Console.WriteLine("\n\n========== ZADANIE 2: Walidacja ==========");

var goodOrder = SampleData.Orders[1]; // kompletne zamowienie bez naruszen
var badOrder = SampleData.Orders[5];  // data z przyszlosci + ujemna ilosc

Console.WriteLine($"\nWalidacja zamowienia #{goodOrder.Id} (powinno przejsc):");
PrintValidationResult(OrderValidator.ValidateAll(goodOrder));

Console.WriteLine($"\nWalidacja zamowienia #{badOrder.Id} (powinno zlamac kilka regul):");
PrintValidationResult(OrderValidator.ValidateAll(badOrder));

void PrintValidationResult(List<string> errors)
{
    if (errors.Count == 0)
    {
        Console.WriteLine("  OK - brak bledow.");
    }
    else
    {
        foreach (var err in errors)
        {
            Console.WriteLine($"  BLAD: {err}");
        }
    }
}
