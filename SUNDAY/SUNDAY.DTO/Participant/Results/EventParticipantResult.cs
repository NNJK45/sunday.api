using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Participant.Results
{
    public class EventParticipantResult
    {
        [JsonPropertyName("name")]
        public string? Name { set; get; }
        [JsonPropertyName("emailAddress")]
        public string? EmailAddress { set; get; }
        [JsonPropertyName("phoneNumber")]
        public string? PhoneNumber { set; get; }
        [JsonPropertyName("package")]
        public string? Package { set; get; }
        [JsonPropertyName("amount")]
        public int? Amount { set; get; }
        [JsonPropertyName("paid")]
        public bool? Paid { set; get; }
        [JsonPropertyName("scannedDate")]
        public DateTime? ScannedDate { set; get; }
    }
}
