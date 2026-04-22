using System.Globalization;
using System.Xml.Linq;
using OrderFlow.Console.Models;

namespace OrderFlow.Console.Persistence;

public class XmlReportBuilder
{
    // Cala struktura budowana wylacznie przez LINQ to XML (XElement/XAttribute) - bez XmlSerializer,
    // bez sklejania stringow. Agregacje licza sie przez LINQ (GroupBy po statusie i po kliencie).
    public XDocument BuildReport(IEnumerable<Order> orders)
    {
        var orderList = orders.ToList();

        var summary = new XElement("summary",
            new XAttribute("totalOrders", orderList.Count),
            new XAttribute("totalRevenue", FormatAmount(orderList.Sum(o => o.TotalAmount))));

        var byStatus = new XElement("byStatus",
            orderList
                .GroupBy(o => o.Status)
                .Select(g => new XElement("status",
                    new XAttribute("name", g.Key),
                    new XAttribute("count", g.Count()),
                    new XAttribute("revenue", FormatAmount(g.Sum(o => o.TotalAmount))))));

        var byCustomer = new XElement("byCustomer",
            orderList
                .GroupBy(o => o.Customer)
                .Select(g => new XElement("customer",
                    new XAttribute("id", g.Key.Id),
                    new XAttribute("name", g.Key.Name),
                    new XAttribute("isVip", g.Key.IsVip ? "true" : "false"),
                    new XElement("orderCount", g.Count()),
                    new XElement("totalSpent", FormatAmount(g.Sum(o => o.TotalAmount))),
                    new XElement("orders",
                        g.Select(o => new XElement("orderRef",
                            new XAttribute("id", o.Id),
                            new XAttribute("total", FormatAmount(o.TotalAmount))))))));

        var report = new XElement("report",
            new XAttribute("generated", DateTime.Now.ToString("s", CultureInfo.InvariantCulture)),
            summary,
            byStatus,
            byCustomer);

        return new XDocument(report);
    }

    public async Task SaveReportAsync(XDocument report, string path)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var stream = new FileStream(path, FileMode.Create, FileAccess.Write);
        await report.SaveAsync(stream, SaveOptions.None, CancellationToken.None);
    }

    // Nie czyta zamowien z pamieci - parsuje raport XML z dysku przez LINQ to XML.
    public async Task<IEnumerable<int>> FindHighValueOrderIdsAsync(string reportPath, decimal threshold)
    {
        if (!File.Exists(reportPath))
        {
            return Enumerable.Empty<int>();
        }

        await using var stream = new FileStream(reportPath, FileMode.Open, FileAccess.Read);
        var document = await XDocument.LoadAsync(stream, LoadOptions.None, CancellationToken.None);

        return document
            .Descendants("orderRef")
            .Where(e => decimal.Parse((string)e.Attribute("total")!, CultureInfo.InvariantCulture) > threshold)
            .Select(e => (int)e.Attribute("id")!)
            .Distinct()
            .OrderBy(id => id)
            .ToList();
    }

    private static string FormatAmount(decimal amount) => amount.ToString("F2", CultureInfo.InvariantCulture);
}
