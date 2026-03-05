using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Ticket.Requests
{
    public class TicketRequest
    {
        [JsonPropertyName("userId")]
        public string? UserId { set; get; }
        [JsonPropertyName("name")]
        public string? Name { set; get; }
        [JsonPropertyName("category")]
        public string Category { get; set; } = string.Empty;

        [JsonPropertyName("ticketTemplate")]
        public string TicketTemplate { set; get; } = string.Empty;

    }
}
