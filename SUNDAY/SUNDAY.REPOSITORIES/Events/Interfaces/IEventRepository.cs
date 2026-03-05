using SUNDAY.DTO.Event.Requests;
using SUNDAY.DTO.Event.Results;
using SUNDAY.DTO.Participant.Results;

namespace SUNDAY.REPOSITORIES.Events.Interfaces
{
    public interface IEventRepository
    {
        Task<bool> Create(EventRequest newEvent);
        Task<bool> Update(EventRequest newEvent);
        Task<bool> Remove(string userId, string eventId);
        Task<List<EventResult>?> GetUserEvents(string userId, int pageNumber, int numberPerPage);
        Task<List<EventOptionResult>?> GetUserOptionEvents(string userId);
        Task<EventResult?> GetEvent(string eventId);
        Task<List<EventResult>?> GetEventsByCategory(string categoryName, int pageNumber, int numberPerPage);
        Task<List<EventResult>?> GetPublicEvents(int pageNumber, int numberPerPage);
        Task<List<EventResult>?> GetPublicIncomingEvents(int pageNumber, int numberPerPage);
        Task<List<EventResult>?> GetPublicPendingEvents(int pageNumber, int numberPerPage);
        Task<EventResult> Get(string eventId);
        Task<List<EventResult>?> Search(string key, int pageNumber, int numberPerPage);
        Task<EventResultDetails?> GetEventDetails(string eventId);
        Task<EventResultSummary?> GetEventSummary(string eventId);
        Task<EventCountResult?> GetEventCount(string eventId);
        Task<EventToUpdatedResult> GetEventToUpdated(string eventId);
        Task<List<EventResult>?> FilterPublicEvents(
            string? title, string? category,
            bool pending, bool incomming,
            int pageNumber, int numberPerPage
            );

        Task<double?> GetUserTotalRevenueByEvent(string userId, string eventId);
        Task<double?> GetUserTotalDonationByEvent(string userId, string eventId);
        Task<double?> GetUserTotalCashRevenueByEvent(string userId, string eventId);
        Task<double?> GetUserTotalSundayDebtByEvent(string userId, string eventId);
        Task<List<EventReservationStatisticResult>?> GetEventReservationStatistic(string userId, string eventId);

        Task<ListLinkResult> DownloadEventStatistic(string userId, string eventId);
    }
}
