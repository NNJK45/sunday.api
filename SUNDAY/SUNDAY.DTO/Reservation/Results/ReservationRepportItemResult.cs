using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SUNDAY.DTO.Reservation.Results
{
    public class ReservationRepportItemResult
    {
        [JsonPropertyName("eventName")]
        public string EventName { set; get; } = string.Empty;
        [JsonPropertyName("eventThumbnail")]
        public string EventThumbnail { set; get; } = string.Empty;
        [JsonPropertyName("eventCategory")]
        public string EventCategory { set; get; } = string.Empty;
        [JsonPropertyName("totalEvents")]
        public double? TotalEvents { set; get; } = 0;
    }
}
