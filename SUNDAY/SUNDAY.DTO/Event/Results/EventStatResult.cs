using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Event.Results;

public class EventStatResult
{
    [JsonPropertyName("packageName")]
    public string? PackageName { set; get; }
    [JsonPropertyName("totalPlace")]
    public int TotalPlace { set; get; }
    [JsonPropertyName("unitPrice")]
    public double UnitPrice { set; get; }
    [JsonPropertyName("totalPrice")]
    public double TotalPrice { set; get; }
}
