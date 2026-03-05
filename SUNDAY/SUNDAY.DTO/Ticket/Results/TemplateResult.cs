using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Ticket.Results
{
    public class TemplateResult
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("category")]
        public string Category { get; set; } = string.Empty;
        [JsonPropertyName("ticketTemplate")]
        public string TicketTemplate { set; get; } = string.Empty;
    }
}
