using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUNDAY.DTO.Withdraw.Requests
{
    public class DrawRequest
    {
        public string transaction_amount { get; set; }
        public string transaction_currency { get; set; }
        public string transaction_reason { get; set; }
        public string transaction_operator { get; set; }
        public string app_transaction_ref { get; set; }
        public string customer_phone_number { get; set; }
        public string customer_name { get; set; }
        public string customer_email { get; set; }
        public string customer_lang { get; set; }
    }
}
