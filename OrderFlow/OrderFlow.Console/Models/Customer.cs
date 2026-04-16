using System.Text.Json.Serialization;

namespace OrderFlow.Console.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;

    [JsonPropertyName("vip")]
    public bool IsVip { get; set; }
}
