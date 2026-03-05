using Hangfire;
using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.Reservation.Requests;
using SUNDAY.DTO.Reservation.Results;
using SUNDAY.DTO.Ticket.Results;
using SUNDAY.REPOSITORIES.Reservations.Interfaces;
using SUNDAY.SECURITY.Validation;
using SUNDAY.TOOLS.Crypto;

namespace SUNDAY.API.Controllers
{
    [Route("api/reservations")]
    [ApiController]
    public class ReservationsController : ControllerBase
    {
        private readonly IReservationRepository _reservationRepository;
        public ReservationsController(IReservationRepository reservationRepository)
        {
            _reservationRepository = reservationRepository;
        }

        [HttpPost("create")]
        [APIKEYValidation]
        public async Task<bool> Create([FromBody] ReservationRequest request)
        {
            bool created = true;
            try
            {
                BackgroundJob.Enqueue(() => _reservationRepository.Create(request));
                //created = await _reservationRepository.Create(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return await Task.FromResult(created);
        }

        [HttpGet("manager")]
        [APIKEYValidation]
        public async Task<List<ReservationResult>?> GetManagerReservations([FromQuery] string userId,
            [FromQuery] int pageNumber,
            [FromQuery] int numberPerPage)
        {
            List<ReservationResult>? results = new List<ReservationResult>();

            try
            {
                results = await _reservationRepository.GetManagerReservations(userId, pageNumber, numberPerPage);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }

        [HttpGet("user")]
        [APIKEYValidation]
        public async Task<List<ReservationResult>?> GetUserReservations([FromQuery] string userId,
           [FromQuery] int pageNumber,
           [FromQuery] int numberPerPage)
        {
            List<ReservationResult>? results = new List<ReservationResult>();

            try
            {
                results = await _reservationRepository.GetUserReservations(userId, pageNumber, numberPerPage);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }


        [HttpGet("filter")]
        [APIKEYValidation]
        public async Task<List<ReservationResult>?> FilterReservations([FromQuery] string userId,
            [FromQuery] string? eventTitle,
            [FromQuery] string? package,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate)
        {
            List<ReservationResult>? results = new List<ReservationResult>();

            try
            {
                results = await _reservationRepository.FilterReservations(userId, eventTitle, package, startDate, endDate);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }


        [HttpGet("remove")]
        [APIKEYValidation]
        public async Task<bool> Remove(
           [FromQuery] string userId,
           [FromQuery] string reservationId)
        {
            bool deleted = false;
            try
            {
                deleted = await _reservationRepository.Remove(userId, reservationId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return deleted;
        }

        [HttpGet("repport")]
        [APIKEYValidation]
        public async Task<ReservationRepportResult?> GetManagerBestReservations([FromQuery] string userId)
        {
            ReservationRepportResult? result = new ReservationRepportResult();
            try
            {
                result = await _reservationRepository.GetManagerBestReservations(userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return result;
        }

        [HttpGet("total")]
        [APIKEYValidation]
        public async Task<double?> getManagerTotalEventReserved([FromQuery] string userId)
        {
            double? total = 0;
            try
            {
                total = await _reservationRepository.getManagerTotalEventReserved(userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return total;
        }

        [HttpGet("event/total")]
        [APIKEYValidation]
        public async Task<double?> GetManagerReservationEventCount([FromQuery] string userId, [FromQuery] string eventId)
        {
            double? total = 0;
            try
            {
                total = await _reservationRepository.GetManagerReservationEventCount(userId, eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return total;
        }



        [HttpGet("check/ticket")]
        [APIKEYValidation]
        public async Task<List<Result>?> CheckEventTicket([FromQuery] string userId, [FromQuery] string code)
        {
            List<Result>? result = new();
            try
            {
                result = await _reservationRepository.CheckEventTicket(userId, code);
            }
            catch (Exception ex)
            {
                result?.Add(new Result()
                {
                    Success = false,
                    Message = "QR CODE invalide !"
                });
            }
            return result;

        }

        [HttpPost("check/ticket/client")]
        [APIKEYValidation]
        public async Task<List<Result>?> CheckEventTicketClient([FromBody] CheckerRequest request)
        {
            List<Result>? result = new();
            try
            {
                string encryptedCode = (request.Name + "|" + request.Code).Encrypt();
                result = await _reservationRepository.CheckEventTicket(request.UserId, encryptedCode);
            }
            catch (Exception ex)
            {
                result?.Add(new Result()
                {
                    Success = false,
                    Message = "QR CODE invalide !"
                });
            }
            return result;

        }




        [HttpGet("encrypt")]
        public string EnCrypt(string text)
        {
            return text.Encrypt();
        }

        [HttpGet("decrypt")]
        public string DeCrypt(string text)
        {
            return text.Decrypt();
        }
    }
}
