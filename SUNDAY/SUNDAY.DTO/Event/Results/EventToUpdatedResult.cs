using SUNDAY.DTO.Pricing.Results;
using SUNDAY.DTO.SalePoint.Results;
using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Event.Results
{
    public class EventToUpdatedResult
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }
        [JsonPropertyName("userId")]
        public string? UserId { get; set; }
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
        [JsonPropertyName("address")]
        public string? Address { set; get; }
        [JsonPropertyName("packages")]
        public List<PricingResults>? Packages { set; get; }
        [JsonPropertyName("salesPoints")]
        public List<SalePointResult>? SalesPoints { set; get; }
        [JsonPropertyName("connexionsPoints")]
        public List<ConnexionPointResult>? ConnexionsPoints { set; get; }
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
        [JsonPropertyName("participantCount")]
        public int ParticipantCount { set; get; }
        [JsonPropertyName("isPrivate")]
        public bool IsPrivate { set; get; }
        [JsonPropertyName("onLine")]
        public bool OnLine { set; get; }
        [JsonPropertyName("onLineMeetUrl")]
        public string? OnLineMeetUrl { set; get; }
        [JsonPropertyName("eventTicketCanBeSelled")]
        public bool EventTicketCanBeSelled { set; get; }
        [JsonPropertyName("eventQueueAccepted")]
        public bool EventQueueAccepted { set; get; }
        [JsonPropertyName("createdDate")]
        public DateTime CreatedDate { set; get; }
    }
}
