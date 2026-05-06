using System.Diagnostics;
using OrderFlow.Console.Data;
using OrderFlow.Console.Models;
using OrderFlow.Console.Services;
using OrderFlow.Console.Persistence;
using OrderFlow.Console.Watchers;
using Microsoft.EntityFrameworkCore;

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

// ============================================================
// Zadanie 3 - Action, Func, Predicate
// ============================================================
Console.WriteLine("\n\n========== ZADANIE 3: Predicate / Action / Func ==========");

var processor = new OrderProcessor(SampleData.Orders);

Console.WriteLine("\nZamowienia VIP (Predicate<Order>):");
processor.Filter(OrderProcessor.BelongsToVip).ForEach(o => OrderProcessor.PrintSummary(o));

Console.WriteLine("\nZamowienia o wysokiej wartosci > 1000 zl (Predicate<Order>):");
processor.Filter(OrderProcessor.IsHighValue).ForEach(o => OrderProcessor.PrintSummary(o));

Console.WriteLine("\nWypisanie wszystkich zamowien (Action<Order>):");
processor.ForEach(OrderProcessor.PrintSummary);

Console.WriteLine("\nOznaczanie nowych zamowien jako Processing (Action<Order>):");
processor.ForEach(OrderProcessor.MarkAsProcessing);
processor.ForEach(OrderProcessor.PrintSummary);

Console.WriteLine("\nProjekcja na typ anonimowy (Func<Order, T>):");
var projected = processor.Project(o => new { o.Id, Klient = o.Customer.Name, o.TotalAmount });
foreach (var item in projected)
{
    Console.WriteLine($"  #{item.Id} | {item.Klient} | {item.TotalAmount} zl");
}

Console.WriteLine("\nAgregacje (Func<IEnumerable<Order>, decimal>):");
Console.WriteLine($"  Suma:    {processor.Aggregate(OrderProcessor.SumTotal)} zl");
Console.WriteLine($"  Srednia: {processor.Aggregate(OrderProcessor.AverageTotal):F2} zl");
Console.WriteLine($"  Max:     {processor.Aggregate(OrderProcessor.MaxTotal)} zl");

Console.WriteLine("\nLancuch: filtruj (Predicate) -> sortuj (Func) -> top 2 -> wypisz (Action):");
processor.ShowTopN(
    o => o.Status != OrderStatus.Cancelled,
    o => o.TotalAmount,
    2,
    OrderProcessor.PrintSummary);

// ============================================================
// Zadanie 4 - LINQ (method i query syntax)
// ============================================================
Console.WriteLine("\n\n========== ZADANIE 4: LINQ ==========");

Console.WriteLine("\n1) Zamowienia i suma kwot per miasto klienta (Join, method syntax):");
foreach (var row in OrderQueries.OrdersByCity(SampleData.Orders, SampleData.Customers))
{
    Console.WriteLine($"  {row.City}: {row.OrderCount} zamowien, suma {row.TotalAmount} zl");
}

Console.WriteLine("\n2) Zamowienia posortowane wg wartosci (query syntax):");
foreach (var row in OrderQueries.OrdersBySize(SampleData.Orders))
{
    Console.WriteLine($"  #{row.OrderId}: {row.ItemCount} pozycji, {row.Total} zl");
}

Console.WriteLine("\n3) Wszystkie zakupione produkty, splaszczone (SelectMany):");
foreach (var row in OrderQueries.AllPurchasedProducts(SampleData.Orders))
{
    Console.WriteLine($"  Zamowienie #{row.OrderId}: {row.ProductName} x{row.Quantity}");
}

Console.WriteLine("\n4) Srednia wartosc sprzedazy per kategoria (GroupBy + agregacja):");
foreach (var row in OrderQueries.AverageValuePerCategory(SampleData.Orders))
{
    Console.WriteLine($"  {row.Category}: srednia {row.AverageLineValue:F2} zl, suma {row.TotalLineValue} zl");
}

Console.WriteLine("\n5) Klienci wraz z liczba zamowien, wliczajac klientow bez zamowien (GroupJoin):");
foreach (var row in OrderQueries.CustomersWithOrders(SampleData.Customers, SampleData.Orders))
{
    Console.WriteLine($"  {row.CustomerName}: {row.OrderCount} zamowien, wydal {row.TotalSpent} zl");
}

Console.WriteLine("\n6) Ulubiona kategoria per klient (mixed syntax):");
foreach (var row in OrderQueries.FavoriteCategoryPerCustomer(SampleData.Orders))
{
    Console.WriteLine($"  {row.CustomerName}: {row.FavoriteCategory}");
}

// ============================================================
// Laboratorium 2 - Zadanie 1: Zdarzenia w procesie zamowienia
// ============================================================
Console.WriteLine("\n\n========== LAB2 ZADANIE 1: Zdarzenia ==========");

var pipeline = new OrderPipeline();
var logger = new ConsoleLoggerSubscriber();
var emailNotifier = new EmailNotifierSubscriber();
var statsSubscriber = new StatsSubscriber();

pipeline.StatusChanged += logger.OnStatusChanged;
pipeline.StatusChanged += emailNotifier.OnStatusChanged;
pipeline.StatusChanged += statsSubscriber.OnStatusChanged;
pipeline.ValidationCompleted += logger.OnValidationCompleted;
pipeline.ValidationCompleted += statsSubscriber.OnValidationCompleted;

// Dedykowane zamowienia demo - niezalezne od danych zmienianych w Lab1, zeby pelny
// lancuch New -> Validated -> Processing -> Completed byl widoczny od poczatku.
var pipelineOrders = new List<Order>
{
    new()
    {
        Id = 101,
        CustomerId = SampleData.Customers[0].Id,
        Customer = SampleData.Customers[0],
        OrderDate = DateTime.Now,
        Status = OrderStatus.New,
        Items = new List<OrderItem> { new() { Product = SampleData.Products[0], Quantity = 1, UnitPrice = SampleData.Products[0].Price } }
    },
    new()
    {
        Id = 102,
        CustomerId = SampleData.Customers[1].Id,
        Customer = SampleData.Customers[1],
        OrderDate = DateTime.Now,
        Status = OrderStatus.New,
        Items = new List<OrderItem> { new() { Product = SampleData.Products[2], Quantity = 2, UnitPrice = SampleData.Products[2].Price } }
    },
    new()
    {
        Id = 103,
        CustomerId = SampleData.Customers[3].Id,
        Customer = SampleData.Customers[3],
        OrderDate = DateTime.Now,
        Status = OrderStatus.New,
        Items = new List<OrderItem>() // brak pozycji -> walidacja nie przejdzie
    }
};

foreach (var order in pipelineOrders)
{
    Console.WriteLine($"\n>>> Przetwarzanie zamowienia #{order.Id}");
    pipeline.ProcessOrder(order);
}

Console.WriteLine();
statsSubscriber.PrintSummary();

// ============================================================
// Laboratorium 2 - Zadanie 2: Asynchroniczne pobieranie danych
// ============================================================
Console.WriteLine("\n\n========== LAB2 ZADANIE 2: Async/await ==========");

var simulator = new ExternalServiceSimulator();
var asyncDemoOrders = SampleData.Orders.Take(4).ToList();

Console.WriteLine("\n--- Przetwarzanie SEKWENCYJNE ---");
var sequentialStopwatch = Stopwatch.StartNew();
foreach (var order in asyncDemoOrders)
{
    await simulator.ProcessOrderAsync(order);
}
sequentialStopwatch.Stop();
Console.WriteLine($"Czas calkowity (sekwencyjnie): {sequentialStopwatch.ElapsedMilliseconds} ms");

Console.WriteLine("\n--- Przetwarzanie ROWNOLEGLE (max 3 jednoczesnie, SemaphoreSlim) ---");
var parallelStopwatch = Stopwatch.StartNew();
await simulator.ProcessMultipleOrdersAsync(asyncDemoOrders);
parallelStopwatch.Stop();
Console.WriteLine($"Czas calkowity (rownolegle): {parallelStopwatch.ElapsedMilliseconds} ms");

Console.WriteLine($"\nPorownanie: sekwencyjnie {sequentialStopwatch.ElapsedMilliseconds} ms vs rownolegle {parallelStopwatch.ElapsedMilliseconds} ms");

// ============================================================
// Laboratorium 2 - Zadanie 3: Thread safety w statystykach
// ============================================================
Console.WriteLine("\n\n========== LAB2 ZADANIE 3: Thread safety ==========");

// Duzo "kopii" zamowien, zeby Parallel.ForEach mial realna szanse ujawnic race condition.
var stressOrders = Enumerable.Range(0, 50).SelectMany(_ => SampleData.Orders).ToList();
Console.WriteLine($"\nLiczba zamowien w tescie: {stressOrders.Count}");

Console.WriteLine("\n--- BEZ synchronizacji (Parallel.ForEach, oczekiwane wyniki: niestabilne) ---");
for (var run = 1; run <= 3; run++)
{
    var unsafeStats = new OrderStatisticsUnsafe();
    try
    {
        Parallel.ForEach(stressOrders, order =>
        {
            var errors = OrderValidator.ValidateAll(order);
            unsafeStats.Record(order, errors);
        });
        Console.WriteLine($"  Przebieg {run}: TotalProcessed = {unsafeStats.TotalProcessed} (oczekiwane {stressOrders.Count})");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"  Przebieg {run}: WYJATEK {ex.GetType().Name} - to tez skutek braku synchronizacji (Dictionary).");
    }
}

Console.WriteLine("\n--- Z synchronizacja (lock + Interlocked + ConcurrentDictionary, wyniki zawsze identyczne) ---");
for (var run = 1; run <= 3; run++)
{
    var safeStats = new OrderStatistics();
    Parallel.ForEach(stressOrders, order =>
    {
        var errors = OrderValidator.ValidateAll(order);
        safeStats.Record(order, errors);
    });
    Console.WriteLine($"  Przebieg {run}: TotalProcessed = {safeStats.TotalProcessed} (oczekiwane {stressOrders.Count}), TotalRevenue = {safeStats.TotalRevenue} zl");
}

// ============================================================
// Laboratorium 3 - Zadanie 1: Repozytorium JSON/XML
// ============================================================
Console.WriteLine("\n\n========== LAB3 ZADANIE 1: Repozytorium JSON/XML ==========");

var repository = new OrderRepository();
var jsonPath = Path.Combine("appdata", "orders.json");
var xmlPath = Path.Combine("appdata", "orders.xml");

await repository.SaveToJsonAsync(SampleData.Orders, jsonPath);
await repository.SaveToXmlAsync(SampleData.Orders, xmlPath);
Console.WriteLine($"Zapisano {SampleData.Orders.Count} zamowien do {jsonPath} i {xmlPath}");

var loadedFromJson = await repository.LoadFromJsonAsync(jsonPath);
var loadedFromXml = await repository.LoadFromXmlAsync(xmlPath);

Console.WriteLine("\nRound-trip (zapis -> odczyt):");
Console.WriteLine($"  Oryginal: {SampleData.Orders.Count} zamowien, suma {SampleData.Orders.Sum(o => o.TotalAmount)} zl");
Console.WriteLine($"  Z JSON:   {loadedFromJson.Count} zamowien, suma {loadedFromJson.Sum(o => o.TotalAmount)} zl");
Console.WriteLine($"  Z XML:    {loadedFromXml.Count} zamowien, suma {loadedFromXml.Sum(o => o.TotalAmount)} zl");

Console.WriteLine("\nBrak pliku - LoadFrom...Async ma zwrocic pusta liste zamiast rzucac wyjatek:");
var missingOrders = await repository.LoadFromJsonAsync(Path.Combine("appdata", "nieistniejacy.json"));
Console.WriteLine($"  Wynik: {missingOrders.Count} elementow (oczekiwane 0)");

// ============================================================
// Laboratorium 3 - Zadanie 2: Raport XML (LINQ to XML)
// ============================================================
Console.WriteLine("\n\n========== LAB3 ZADANIE 2: Raport XML (LINQ to XML) ==========");

var reportBuilder = new XmlReportBuilder();
var report = reportBuilder.BuildReport(SampleData.Orders);
var reportPath = Path.Combine("appdata", "report.xml");
await reportBuilder.SaveReportAsync(report, reportPath);
Console.WriteLine($"Raport zapisany do {reportPath}:\n");
Console.WriteLine(report.ToString());

var highValueIds = await reportBuilder.FindHighValueOrderIdsAsync(reportPath, 1000m);
Console.WriteLine($"\nZamowienia o kwocie > 1000 zl (odczytane z pliku XML, nie z pamieci): {string.Join(", ", highValueIds)}");

// ============================================================
// Laboratorium 3 - Zadanie 3: InboxWatcher (FileSystemWatcher)
// ============================================================
Console.WriteLine("\n\n========== LAB3 ZADANIE 3: InboxWatcher ==========");

var inboxPath = "inbox";
using var inboxWatcher = new InboxWatcher(inboxPath, pipeline); // ten sam pipeline + subskrybenci co w LAB2 ZADANIE 1
inboxWatcher.Start();

for (var batch = 1; batch <= 2; batch++)
{
    var batchOrders = new List<Order>
    {
        new()
        {
            Id = 200 + batch * 10 + 1,
            CustomerId = SampleData.Customers[batch % SampleData.Customers.Count].Id,
            Customer = SampleData.Customers[batch % SampleData.Customers.Count],
            OrderDate = DateTime.Now,
            Status = OrderStatus.New,
            Items = new List<OrderItem> { new() { Product = SampleData.Products[0], Quantity = 1, UnitPrice = SampleData.Products[0].Price } }
        },
        new()
        {
            Id = 200 + batch * 10 + 2,
            CustomerId = SampleData.Customers[(batch + 1) % SampleData.Customers.Count].Id,
            Customer = SampleData.Customers[(batch + 1) % SampleData.Customers.Count],
            OrderDate = DateTime.Now,
            Status = OrderStatus.New,
            Items = new List<OrderItem> { new() { Product = SampleData.Products[2], Quantity = 1, UnitPrice = SampleData.Products[2].Price } }
        }
    };

    var inboxFilePath = Path.Combine(inboxPath, $"batch-{batch}.json");
    Console.WriteLine($"\n>>> Wrzucam plik testowy do inbox/: {Path.GetFileName(inboxFilePath)}");
    await repository.SaveToJsonAsync(batchOrders, inboxFilePath);

    await Task.Delay(3000);
}

Console.WriteLine("\nKoniec demo InboxWatcher.");

// ============================================================
// Laboratorium 4 - Zadanie 1: DbContext, relacje, migracje
// ============================================================
Console.WriteLine("\n\n========== LAB4 ZADANIE 1: EF Core - DbContext i migracje ==========");

await using (var migrationContext = new OrderFlowContext())
{
    await migrationContext.Database.MigrateAsync();
    var appliedMigrations = await migrationContext.Database.GetAppliedMigrationsAsync();
    Console.WriteLine($"\nZaaplikowane migracje ({appliedMigrations.Count()}): {string.Join(", ", appliedMigrations)}");
}

// ============================================================
// Laboratorium 4 - Zadanie 2: Seeding i CRUD
// ============================================================
Console.WriteLine("\n\n========== LAB4 ZADANIE 2: Seeding i CRUD ==========");

await using (var db = new OrderFlowContext())
{
    var seeder = new DatabaseSeeder();
    await seeder.SeedAsync(db);

    // CREATE - nowe zamowienie z 2 pozycjami dla istniejacego klienta
    var existingCustomer = await db.Customers.FirstAsync(c => c.Name == "Jan Kowalski");
    var laptop = await db.Products.FirstAsync(p => p.Name == "Laptop");
    var mouse = await db.Products.FirstAsync(p => p.Name == "Mouse");

    var newOrder = new Order
    {
        CustomerId = existingCustomer.Id,
        OrderDate = DateTime.Now,
        Status = OrderStatus.New,
        Items = new List<OrderItem>
        {
            new() { ProductId = laptop.Id, Quantity = 1, UnitPrice = laptop.Price },
            new() { ProductId = mouse.Id, Quantity = 1, UnitPrice = mouse.Price }
        }
    };
    db.Orders.Add(newOrder);
    await db.SaveChangesAsync();
    Console.WriteLine($"\n[CREATE] Dodano zamowienie #{newOrder.Id} z {newOrder.Items.Count} pozycjami dla {existingCustomer.Name}.");

    // READ - zamowienia z Include na Customer i Items.Product
    Console.WriteLine("\n[READ] Zamowienia z bazy (Include Customer + Items.Product):");
    var allOrders = await db.Orders
        .Include(o => o.Customer)
        .Include(o => o.Items).ThenInclude(i => i.Product)
        .ToListAsync();

    foreach (var order in allOrders)
    {
        Console.WriteLine($"  #{order.Id} | {order.Customer.Name} | {order.Status} | {order.Items.Count} pozycji | {order.TotalAmount} zl");
    }

    // UPDATE - status New -> Processing + Notes na zamowieniu, ktore wlasnie utworzylismy
    var orderToUpdate = allOrders.First(o => o.Id == newOrder.Id);
    orderToUpdate.Status = OrderStatus.Processing;
    orderToUpdate.Notes = "Zaktualizowano w demo CRUD (Lab4 Zadanie2).";
    await db.SaveChangesAsync();
    Console.WriteLine($"\n[UPDATE] Zamowienie #{orderToUpdate.Id}: status -> {orderToUpdate.Status}, Notes = \"{orderToUpdate.Notes}\".");

    // DELETE - usuniecie zamowienia o statusie Cancelled
    var cancelledOrder = await db.Orders.FirstOrDefaultAsync(o => o.Status == OrderStatus.Cancelled);
    if (cancelledOrder is not null)
    {
        db.Orders.Remove(cancelledOrder);
        await db.SaveChangesAsync();
        Console.WriteLine($"\n[DELETE] Usunieto zamowienie #{cancelledOrder.Id} (status Cancelled).");
    }

}

// DELETE - probuj usunac klienta, ktory ma zamowienia -> DeleteBehavior.Restrict powinien to odrzucic.
// Swiezy, osobny kontekst - zeby Order powiazane z tym klientem nie byly juz wczesniej zaladowane
// do change trackera (inaczej EF Core wykryje zerwana relacje sam, zanim zapytanie trafi do bazy).
await using (var deleteAttemptContext = new OrderFlowContext())
{
    var customerWithOrders = await deleteAttemptContext.Customers.FirstAsync(c => c.Name == "Anna Nowak");
    Console.WriteLine($"\n[DELETE] Probuje usunac klienta {customerWithOrders.Name} (ma zamowienia, DeleteBehavior.Restrict):");
    deleteAttemptContext.Customers.Remove(customerWithOrders);
    try
    {
        await deleteAttemptContext.SaveChangesAsync();
        Console.WriteLine("  Usunieto - to nie powinno sie zdarzyc!");
    }
    catch (DbUpdateException ex)
    {
        Console.WriteLine($"  Operacja odrzucona przez baze (FK RESTRICT): {ex.InnerException?.Message ?? ex.Message}");
    }
}
