using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Ticket.Results
{
    public class TicketResult
    {
        [JsonPropertyName("eventTitle")]
        public string EventTitle { set; get; } = string.Empty;
        [JsonPropertyName("eventThumbnail")]
        public string EventThumbnail { set; get; } = string.Empty;
        [JsonPropertyName("address")]
        public string Address { set; get; } = string.Empty;
        [JsonPropertyName("fullName")]
        public string FullName { set; get; } = string.Empty;
        [JsonPropertyName("package")]
        public string Package { set; get; } = string.Empty;
        [JsonPropertyName("startDate")]
        public string StartDate { set; get; } = string.Empty;
        [JsonPropertyName("endDate")]
        public string EndDate { set; get; } = string.Empty;
        [JsonPropertyName("isPaid")]
        public bool IsPaid { set; get; } = false;

    }
}
