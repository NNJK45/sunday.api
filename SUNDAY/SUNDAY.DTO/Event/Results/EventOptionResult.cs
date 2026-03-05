using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Event.Results;

public class EventOptionResult
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }
    [JsonPropertyName("title")]
    public string? Title { set; get; }
    [JsonPropertyName("thumbnail")]
    public string? Thumbnail { get; set; }
    [JsonPropertyName("logo")]
    public string? Logo { set; get; }
}
