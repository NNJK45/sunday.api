using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SUNDAY.DTO.Reservation.Results
{
    public class ReservationDetailsResult
    {
        [JsonPropertyName("code")]
        public string? Code { set; get; }
        [JsonPropertyName("totalAmountToPaid")]
        public double? TotalAmountToPaid { set; get; }
        [JsonPropertyName("paid")]
        public bool? Paid { get; set; }
        [JsonPropertyName("createdDate")]
        public DateTime CreatedDate { set; get; }
    }
}
