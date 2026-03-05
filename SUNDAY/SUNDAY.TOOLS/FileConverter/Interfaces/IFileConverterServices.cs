using SUNDAY.DTO.Event.Results;
using SUNDAY.DTO.Participant.Results;

namespace SUNDAY.TOOLS.FileConverter.Interfaces
{
    public interface IFileConverterServices
    {
        Task<string> HTMLtoPDFITextAsync(string code, string userName,
            string organisateur, string emailOrganisateur, string phoneOrganisateur, string eventTitle,
            string eventStartDate, string eventStartHour, string eventEndDate, string eventEndHour, string address,
            string onLineMeetUrl, string price, string eventCover, string contact, string outputPath);

        Task<string> PDFITextGeneratorAsync(string code, string userName,
            string organisateur, string emailOrganisateur, string phoneOrganisateur, string eventTitle,
            string eventStartDate, string eventStartHour, string eventEndDate, string eventEndHour, string address,
            string onLineMeetUrl, string package, string price, string eventCover, string contact);

        Task<string> PDFITextGeneratorV2Async(bool paiementCash, string code, string userName,
            string organisateur, string emailOrganisateur, string phoneOrganisateur, string eventTitle,
            DateTime eventStartDatetime, DateTime eventEndDatetime, string address, string place,
            string onLineMeetUrl, string package, string price, string eventCover, string contact, string numeroPlace = "N/A");

        Task<string> GenerateParticipantListPdf(
            List<EventParticipantResult> participants, string eventName, int f = 0);

        Task<string> GenerateEventStatisticPdf(
           string eventName, string date, int participantCount, int totalPlace,
           int totalAvaillablePlace, int totalScanner, double participationPercentage,
           double totalRevenue, double totalRevenuePercentage,
           string imagePath, List<EventStatResult>? stats);
        Task<string> GenerateEventStatisticV2Pdf(
            string eventName, string date, int participantCount, int totalPlace,
            int totalAvaillablePlace, int totalScanner, double participationPercentage,
            double totalRevenue, double totalRevenuePercentage,
            string imagePath, List<EventStatResult>? stats);

        Task<string> GenerateReservationEventQRCodePdf(string code, string name, string eventName);
    }
}
