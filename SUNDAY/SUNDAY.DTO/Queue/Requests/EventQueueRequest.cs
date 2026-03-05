using SUNDAY.DTO.Participant.Requests;
using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Queue.Requests
{
    public class EventQueueRequest
    {
        [JsonPropertyName("code")]
        public string? Code { get; set; }
        [JsonPropertyName("userId")]
        public string? UserId { set; get; }
        [JsonPropertyName("eventId")]
        public string? EventId { set; get; }
        [JsonPropertyName("participants")]
        public List<ParticipantRequest>? Participants { get; set; }
        [JsonPropertyName("invitationSendMethod")]
        public List<string>? InvitationSendMethod { get; set; }
        [JsonPropertyName("pricingPackage")]
        public string? PricingPackage { set; get; }
    }
}
