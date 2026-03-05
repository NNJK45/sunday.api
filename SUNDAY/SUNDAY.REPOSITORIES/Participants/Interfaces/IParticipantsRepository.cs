using SUNDAY.DAL.Models.Participants;
using SUNDAY.DTO.Participant.Results;
using SUNDAY.DTO.Reservation.Requests;

namespace SUNDAY.REPOSITORIES.Participants.Interfaces
{
    public interface IParticipantsRepository
    {
        Task<List<ParticipantDocument>?> Create(ReservationRequest reservation, string packageName, int? price);
        Task<List<ParticipantResult>> GetEventParticipantsByEventCode(string reservationCode);
        Task<List<EventParticipantResult>> GetUserEventParticipants(string eventId, int pageNumber, int numberPerPage);
        Task<ListLinkResult> DownloadUserEventParticipantsFileAsync(string eventId);
        Task<ListLinkResult> DownloadUserEventPresentParticipantsFileAsync(string eventId);
        Task<ListLinkResult> DownloadUserEventAbscentParticipantsFileAsync(string eventId);
        Task SetParticipantPresenceOnEvent(string participantId);
        Task<List<EventParticipantResult>> GetUserEventPresentParticipants(string eventId, int pageNumber, int numberPerPage);
        Task<List<EventParticipantResult>> GetUserEventAbscentParticipants(string eventId, int pageNumber, int numberPerPage);

        Task<ParticipantCountResult> GetEventParticipantCountAsync(string eventId);
        Task<ListLinkResult?> DownloadParticipantTicket(string participantId);
        Task<(DateTime?, bool?)> GetParticipantScannedDate(string participantId);
    }
}
