using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Event.Results
{
    public class EventResultSummary
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }
        [JsonPropertyName("title")]
        public string? Title { set; get; }
        [JsonPropertyName("eventCoverThumbnail")]
        public string? EventCoverThumbnail { set; get; }
        [JsonPropertyName("eventThumbnail")]
        public string? EventThumbnail { set; get; }
        [JsonPropertyName("description")]
        public string? Description { set; get; }
        [JsonPropertyName("category")]
        public string? Category { set; get; }
        [JsonPropertyName("onLine")]
        public bool OnLine { set; get; }
        [JsonPropertyName("eventStartDate")]
        public DateTime? EventStartDate { set; get; }
        [JsonPropertyName("eventStartHour")]
        public DateTime? EventStartHour { set; get; }
    }
}
