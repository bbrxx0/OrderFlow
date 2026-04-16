using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text;
using System.Xml.Serialization;
using OrderFlow.Console.Models;

namespace OrderFlow.Console.Persistence;

public class OrderRepository
{
    // Wspolne opcje JSON: wciecia, camelCase, bez ucieczki polskich znakow, enumy jako tekst.
    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    private static readonly XmlSerializer XmlOrdersSerializer =
        new(typeof(List<Order>), new XmlRootAttribute("Orders"));

    public async Task SaveToJsonAsync(IEnumerable<Order> orders, string path)
    {
        EnsureDirectoryExists(path);

        await using var stream = new FileStream(path, FileMode.Create, FileAccess.Write);
        await JsonSerializer.SerializeAsync(stream, orders.ToList(), JsonOptions);
    }

    public async Task<List<Order>> LoadFromJsonAsync(string path)
    {
        if (!File.Exists(path))
        {
            return new List<Order>();
        }

        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read);
        var orders = await JsonSerializer.DeserializeAsync<List<Order>>(stream, JsonOptions);
        return orders ?? new List<Order>();
    }

    public async Task SaveToXmlAsync(IEnumerable<Order> orders, string path)
    {
        EnsureDirectoryExists(path);

        await using var stream = new FileStream(path, FileMode.Create, FileAccess.Write);
        await using var writer = new StreamWriter(stream, new UTF8Encoding(false));
        XmlOrdersSerializer.Serialize(writer, orders.ToList());
    }

    public async Task<List<Order>> LoadFromXmlAsync(string path)
    {
        if (!File.Exists(path))
        {
            return new List<Order>();
        }

        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read);
        using var reader = new StreamReader(stream);
        var orders = (List<Order>?)XmlOrdersSerializer.Deserialize(reader);
        return orders ?? new List<Order>();
    }

    private static void EnsureDirectoryExists(string path)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }
}
