using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUNDAY.DTO.Reservation.Results
{
    public class ReservationRepportResult
    {
        public List<ReservationRepportItemResult> items { set; get; } = new List<ReservationRepportItemResult>();
        public double TotalEvents { set; get; } = 0;
    }
}
