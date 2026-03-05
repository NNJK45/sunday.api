using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SUNDAY.DTO.Location.Requests
{
    public class LocationRequest
    {
        [JsonPropertyName("id")]
        public string Id { set; get; } = string.Empty;
        [JsonPropertyName("userId")]
        public string UserId { set; get; } = string.Empty;
        [JsonPropertyName("country")]
        public string Country { set; get; } = string.Empty;
        [JsonPropertyName("city")]
        public string City { set; get; } = string.Empty;
        [JsonPropertyName("address")]
        public string Address { set; get; } = string.Empty;
        [JsonPropertyName("postalCode")]
        public string PostalCode { set; get; } = string.Empty;
    }
}
