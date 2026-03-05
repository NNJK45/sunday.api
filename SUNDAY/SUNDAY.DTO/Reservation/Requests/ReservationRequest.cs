using SUNDAY.DTO.Participant.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SUNDAY.DTO.Reservation.Requests
{
    public class ReservationRequest
    {
        [JsonPropertyName("code")]
        public string? Code { set; get; }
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
