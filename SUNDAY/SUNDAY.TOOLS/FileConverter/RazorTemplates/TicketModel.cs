using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUNDAY.TOOLS.FileConverter.RazorTemplates
{

    public class TicketModel : PageModel
    {

        public string EventTitle { get; set; } = string.Empty;
        public string Organisateur { get; set; } = string.Empty;
        public string Base64EventImage { get; set; } = string.Empty;
        public string Base64QrCode { get; set; } = string.Empty;
        public string ParticipantName { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string NumeroPlace { get; set; } = string.Empty;
        public string TicketType { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Place { get; set; } = string.Empty;
        public string Base64SundayLogo { get; set; } = string.Empty;

        public bool PaiementCash { get; set; }

        public void OnGet()
        {

        }
    }
}
