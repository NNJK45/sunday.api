using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SUNDAY.TOOLS.FileConverter.RazorTemplates
{
    public class StatistiquesModel : PageModel
    {

        public PieChart Chart1 { get; set; } = new PieChart();

        public PieChart Chart2 { get; set; } = new PieChart();

        public string Base64SundayLogo { get; set; } = string.Empty;

        public string Base64EventImage { get; set; } = string.Empty;

        public string EventTitle { get; set; } = string.Empty;

        public string EventDates { get; set; } = string.Empty;

        public double AllocatedPlaces { get; set; }

        public double SoldPlaces { get; set; }

        public double ScannedPlaces { get; set; }

        public List<VenteForfait> VentesForfaits { get; set; } = new List<VenteForfait>();

        public void OnGet()
        {

        }
    }

    public class VenteForfait
    {
        public string Name { get; set; } = string.Empty;

        public double UnitPrice { get; set; }

        public int SoldPlaces { get; set; }

        public double TotalPrice { get; set; }
    }

    public class PieChart
    {
        public PieChart()
        {
            this.Slices = new List<PieChartSlice>();
        }

        public string Title { get; set; } = string.Empty;

        public double Total { get { return Slices.Sum(x => x.Value); } }

        public List<PieChartSlice> Slices { get; set; }

        public class PieChartSlice
        {
            public double Value { get; set; }

            public string Label { get; set; } = string.Empty;

            public string Color { get; set; } = string.Empty;

            public string TextColor { get; set; } = string.Empty;
        }

    }
}
