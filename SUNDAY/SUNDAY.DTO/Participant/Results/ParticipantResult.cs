using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Participant.Results
{
    public class ParticipantResult
    {
        [JsonPropertyName("name")]
        public string? Name { set; get; }
        [JsonPropertyName("emailAddress")]
        public string? EmailAddress { set; get; }
        [JsonPropertyName("phoneNumber")]
        public string? PhoneNumber { set; get; }
        [JsonPropertyName("ticketLink")]
        public string? TicketLink { set; get; }
    }
}
