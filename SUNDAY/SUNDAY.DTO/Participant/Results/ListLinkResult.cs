using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Participant.Results
{
    public class ListLinkResult
    {
        [JsonPropertyName("downloadLink")]
        public string? DownloadLink { set; get; }
    }
}
