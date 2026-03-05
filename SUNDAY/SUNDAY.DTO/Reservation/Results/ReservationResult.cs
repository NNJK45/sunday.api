
using SUNDAY.DTO.Participant.Results;
using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Reservation.Results
{
    public class ReservationResult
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
        [JsonPropertyName("participants")]
        public List<ParticipantResult> Participants { set; get; } = new List<ParticipantResult>();
        [JsonPropertyName("paid")]
        public bool? Paid { set; get; } = false;
        [JsonPropertyName("reservationDate")]
        public DateTime ReservationDate { set; get; }
        [JsonPropertyName("eventEndDate")]
        public DateTime? EventEndDate { set; get; }

    }
}
