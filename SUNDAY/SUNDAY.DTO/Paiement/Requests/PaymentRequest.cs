using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SUNDAY.DTO.Paiement.Requests
{
    public class PaymentRequest
    {
        [JsonPropertyName("userName")]
        public string UserName { set; get; } = string.Empty;
        [JsonPropertyName("phoneNumber")]
        public string PhoneNumber { set; get; } = string.Empty;
        [JsonPropertyName("email")]
        public string Email { set; get; } = string.Empty;
        [JsonPropertyName("orderId")]
        public string OrderId { get; set; } = string.Empty;
        [JsonPropertyName("paiementMethod")]
        public string PaiementMethod { set; get; } = string.Empty;
        [JsonPropertyName("creditCardNumber")]
        public string CreditCardNumber { set; get; } = string.Empty;
        [JsonPropertyName("paiementPhoneNumber")]
        public string PaiementPhoneNumber { set; get; } = string.Empty;
    }
}
