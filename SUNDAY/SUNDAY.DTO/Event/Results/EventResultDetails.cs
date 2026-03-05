using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Event.Results
{
    public class EventResultDetails
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }
        [JsonPropertyName("address")]
        public string? Address { set; get; }
        [JsonPropertyName("place")]
        public string? Place { set; get; }
        [JsonPropertyName("city")]
        public string? City { set; get; }
        [JsonPropertyName("eventStartDate")]
        public DateTime EventStartDate { set; get; }
        [JsonPropertyName("eventEndDate")]
        public DateTime EventEndDate { set; get; }
        [JsonPropertyName("eventStartHour")]
        public DateTime EventStartHour { set; get; }
        [JsonPropertyName("eventEndHour")]
        public DateTime EventEndHour { set; get; }
        [JsonPropertyName("description")]
        public string? Description { set; get; }
        [JsonPropertyName("onLine")]
        public bool OnLine { set; get; }
        [JsonPropertyName("EventQueueAccepted")]
        public bool EventQueueAccepted { set; get; }
    }
}
