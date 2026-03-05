using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Event.Results
{
    public class EventReservationStatisticResult
    {
        [JsonPropertyName("packageName")]
        public string? PackageName { set; get; }
        [JsonPropertyName("percentage")]
        public double Percentage { set; get; }
        [JsonPropertyName("number")]
        public int Number { set; get; }
    }
}
