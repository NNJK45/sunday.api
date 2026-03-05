using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SUNDAY.DTO.Paiement.Requests
{
    public class ConfirmationPaymentRequest
    {
        public string application { get; set; } = string.Empty;
        public string app_transaction_ref { get; set; } = string.Empty;
        public string operator_transaction_ref { get; set; } = string.Empty;
        public string transaction_ref { get; set; } = string.Empty;
        public string transaction_type { get; set; } = string.Empty;
        public int transaction_amount { get; set; } = 0;
        public int transaction_fees { get; set; } = 0;
        public string transaction_currency { get; set; } = string.Empty;
        public string transaction_operator { get; set; } = string.Empty;
        public string transaction_status { get; set; } = string.Empty;
        public string transaction_reason { get; set; } = string.Empty;
        public string transaction_message { get; set; } = string.Empty;
        public string customer_phone_number { get; set; } = string.Empty;
        public string signature { get; set; } = string.Empty;
    }
}
