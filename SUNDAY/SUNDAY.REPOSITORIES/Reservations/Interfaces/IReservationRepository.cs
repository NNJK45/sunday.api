using SUNDAY.DTO.Reservation.Requests;
using SUNDAY.DTO.Reservation.Results;
using SUNDAY.DTO.Ticket.Results;

namespace SUNDAY.REPOSITORIES.Reservations.Interfaces
{
    public interface IReservationRepository
    {
        Task<bool> Create(ReservationRequest request);

        Task<bool> Remove(string userId, string reservationId);

        Task<List<ReservationResult>?> GetManagerReservations(string userId, int pageNumber, int numberPerPage);

        Task<List<ReservationResult>?> GetUserReservations(string userId, int pageNumber, int numberPerPage);

        Task<List<ReservationResult>?> FilterReservations(string userId, string? eventTitle, string? package,
            DateTime? startDate, DateTime? endDate);

        Task<double?> getManagerTotalEventReserved(string userId);

        Task<ReservationRepportResult?> GetManagerBestReservations(string userId);

        Task<List<Result>?> CheckEventTicket(string userId, string code);

        Task<double?> GetManagerReservationEventCount(string userId, string eventId);



    }
}
