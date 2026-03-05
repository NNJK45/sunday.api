using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Participant.Requests
{
    public class ParticipantRequest
    {
        [JsonPropertyName("name")]
        public string? Name { set; get; }
        [JsonPropertyName("emailAddress")]
        public string? EmailAddress { set; get; }
        [JsonPropertyName("phoneNumber")]
        public string? PhoneNumber { set; get; }
        [JsonPropertyName("inQueue")]
        public bool InQueue { set; get; }
    }
}
