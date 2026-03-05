
using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Storage.Requests;

public class FileRequest
{
    [JsonPropertyName("base64")]
    public string Base64 { set; get; } = string.Empty;
    [JsonPropertyName("fileName")]
    public string FileName { set; get; } = string.Empty;
}
