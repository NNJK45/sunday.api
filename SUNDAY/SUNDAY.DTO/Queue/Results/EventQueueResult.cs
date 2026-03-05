using SUNDAY.DTO.Participant.Results;
using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Queue.Results
{
    public class EventQueueResult
    {
        [JsonPropertyName("id")]
        public string Id { set; get; } = string.Empty;
        [JsonPropertyName("eventName")]
        public string? EventName { set; get; } = string.Empty;
        [JsonPropertyName("eventThumbnail")]
        public string? EventThumbnail { set; get; } = string.Empty;
        [JsonPropertyName("package")]
        public string? Package { set; get; } = string.Empty;
        [JsonPropertyName("price")]
        public double? Price { set; get; }
        [JsonPropertyName("totalPrice")]
        public double? TotalPrice { set; get; }
        [JsonPropertyName("participant")]
        public ParticipantResult Participant { set; get; } = new();
        [JsonPropertyName("invitationReceivedMethod")]
        public List<string>? InvitationReceivedMethod { get; set; } = new List<string>();
        [JsonPropertyName("position")]
        public int Position { set; get; } = 0;
        [JsonPropertyName("paid")]
        public bool? Accepted { set; get; } = false;
        [JsonPropertyName("reservationDate")]
        public DateTime AddedDate { set; get; }
        [JsonPropertyName("eventEndDate")]
        public DateTime? EventEndDate { set; get; }
    }
}
