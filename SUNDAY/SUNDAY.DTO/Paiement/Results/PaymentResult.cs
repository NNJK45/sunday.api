using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SUNDAY.DTO.Paiement.Results
{
    public class PaymentResult
    {
        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;
        [JsonPropertyName("transaction_ref")]
        public string Transaction_ref { get; set; } = string.Empty;
        [JsonPropertyName("action")]
        public string Action { get; set; } = string.Empty;
        [JsonPropertyName("ussd")]
        public string Ussd { get; set; } = string.Empty;
    }
}
