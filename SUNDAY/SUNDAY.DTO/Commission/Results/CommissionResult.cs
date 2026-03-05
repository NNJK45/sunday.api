using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SUNDAY.DTO.Commission.Results
{
    public class CommissionResult
    {
        [JsonPropertyName("min")]
        public double Min { set; get; } = 0;
        [JsonPropertyName("max")]
        public double Max { set; get; } = 0;
        [JsonPropertyName("percentage")]
        public double Percentage { set; get; } = 0;
    }
}
