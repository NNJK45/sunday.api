using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.Event.Requests;
using SUNDAY.DTO.Event.Results;
using SUNDAY.DTO.Participant.Results;
using SUNDAY.REPOSITORIES.Events.Interfaces;
using SUNDAY.SECURITY.Validation;

namespace SUNDAY.API.Controllers
{
    [Route("api/events")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IEventRepository _eventRepository;
        public EventsController(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

        [HttpPost("create")]
        [APIKEYValidation]
        public async Task<bool> Create([FromBody] EventRequest newEvent)
        {
            bool created = false;
            try
            {
                created = await _eventRepository.Create(newEvent);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return await Task.FromResult(created);
        }


        [HttpPost("updated")]
        [APIKEYValidation]
        public async Task<bool> Update([FromBody] EventRequest newEvent)
        {
            bool updated = false;
            try
            {
                updated = await _eventRepository.Update(newEvent);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return updated;
        }



        [HttpGet("remove")]
        [APIKEYValidation]
        public async Task<bool> Remove(
            [FromQuery] string userId,
            [FromQuery] string eventId)
        {
            bool deleted = false;
            try
            {
                deleted = await _eventRepository.Remove(userId, eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return deleted;
        }




        [HttpGet("user/events")]
        [APIKEYValidation]
        public async Task<List<EventResult>?> GetUserEvents(
            [FromQuery] string userId,
            [FromQuery] int pageNumber,
            [FromQuery] int numberPerPage)
        {

            List<EventResult>? results = default;
            try
            {
                results = await _eventRepository.GetUserEvents(userId, pageNumber, numberPerPage);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return await Task.FromResult(results);
        }

        [HttpGet("user/events/option")]
        [APIKEYValidation]
        public async Task<List<EventOptionResult>?> GetUserOptionEvents(
            [FromQuery] string userId)
        {

            List<EventOptionResult>? results = default;
            try
            {
                results = await _eventRepository.GetUserOptionEvents(userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return await Task.FromResult(results);
        }



        [HttpGet("public/events")]
        [APIKEYValidation]
        public async Task<List<EventResult>?> GetEvents(
           [FromQuery] int pageNumber,
           [FromQuery] int numberPerPage)
        {

            List<EventResult>? results = default;
            try
            {
                results = await _eventRepository.GetPublicEvents(pageNumber, numberPerPage);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }

        [HttpGet("public/incomming/events")]
        [APIKEYValidation]
        public async Task<List<EventResult>?> GetIncommingEvents(
           [FromQuery] int pageNumber,
           [FromQuery] int numberPerPage)
        {

            List<EventResult>? results = default;
            try
            {
                results = await _eventRepository.GetPublicIncomingEvents(pageNumber, numberPerPage);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }

        [HttpGet("public/pending/events")]
        [APIKEYValidation]
        public async Task<List<EventResult>?> GetPendingEvents(
           [FromQuery] int pageNumber,
           [FromQuery] int numberPerPage)
        {

            List<EventResult>? results = default;
            try
            {
                results = await _eventRepository.GetPublicPendingEvents(pageNumber, numberPerPage);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }


        [HttpGet("public/filter/events")]
        [APIKEYValidation]
        public async Task<List<EventResult>?> FilterPublicEvents(
            [FromQuery] string? title,
            [FromQuery] string? category,
            [FromQuery] bool pending,
            [FromQuery] bool incomming,
            [FromQuery] int pageNumber,
            [FromQuery] int numberPerPage)
        {

            List<EventResult>? results = default;
            try
            {
                results = await _eventRepository.FilterPublicEvents(title, category,
                    pending, incomming, pageNumber, numberPerPage);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }



        [HttpGet("search/events")]
        [APIKEYValidation]
        public async Task<List<EventResult>?> Search(
          [FromQuery] string key,
          [FromQuery] int pageNumber,
          [FromQuery] int numberPerPage)
        {

            List<EventResult>? results = default;
            try
            {
                results = await _eventRepository.Search(key, pageNumber, numberPerPage);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }




        [HttpGet("category/events")]
        [APIKEYValidation]
        public async Task<List<EventResult>?> GetEventsByCategory(
            [FromQuery] string categoryName,
           [FromQuery] int pageNumber,
           [FromQuery] int numberPerPage)
        {

            List<EventResult>? results = default;
            try
            {
                results = await _eventRepository.GetEventsByCategory(categoryName, pageNumber, numberPerPage);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }




        [HttpGet("event")]
        [APIKEYValidation]
        public async Task<EventResult?> GetEvent(
            [FromQuery] string eventId)
        {

            EventResult? result = default;
            try
            {
                result = await _eventRepository.GetEvent(eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return await Task.FromResult(result);
        }

        [HttpGet("event/count")]
        [APIKEYValidation]
        public async Task<EventCountResult?> GetEventCount(
           [FromQuery] string eventId)
        {

            EventCountResult? result = default;
            try
            {
                result = await _eventRepository.GetEventCount(eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return await Task.FromResult(result);
        }




        [HttpGet("event/details")]
        [APIKEYValidation]
        public async Task<EventResultDetails?> GetEventDeatils(
            [FromQuery] string eventId)
        {

            EventResultDetails? result = default;
            try
            {
                result = await _eventRepository.GetEventDetails(eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return await Task.FromResult(result);
        }




        [HttpGet("event/summary")]
        [APIKEYValidation]
        public async Task<EventResultSummary?> GetEventSummary(
           [FromQuery] string eventId)
        {

            EventResultSummary? result = default;
            try
            {
                result = await _eventRepository.GetEventSummary(eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return await Task.FromResult(result);
        }


        [HttpGet("event/toupdate")]
        [APIKEYValidation]
        public async Task<EventToUpdatedResult?> GetEventToUpdated([FromQuery] string eventId)
        {
            EventToUpdatedResult? result = null;
            try
            {
                result = await _eventRepository.GetEventToUpdated(eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return await Task.FromResult(result);
        }

        [HttpGet("event/revenue")]
        [APIKEYValidation]
        public async Task<double?> GetUserTotalRevenueByEvent([FromQuery] string userId, [FromQuery] string eventId)
        {
            double? totalRevenue = null;
            try
            {
                totalRevenue = await _eventRepository.GetUserTotalRevenueByEvent(userId, eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return totalRevenue;
        }
        [HttpGet("event/donation")]
        [APIKEYValidation]
        public async Task<double?> GetUserTotalDonationByEvent([FromQuery] string userId, [FromQuery] string eventId)
        {
            double? totalRevenue = null;
            try
            {
                totalRevenue = await _eventRepository.GetUserTotalDonationByEvent(userId, eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return totalRevenue;
        }

        [HttpGet("event/statistic")]
        [APIKEYValidation]
        public async Task<List<EventReservationStatisticResult>?> GetEventReservationStatistic([FromQuery] string userId, [FromQuery] string eventId)
        {
            List<EventReservationStatisticResult>? results = null;
            try
            {
                results = await _eventRepository.GetEventReservationStatistic(userId, eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }

        [HttpGet("event/report")]
        [APIKEYValidation]
        public async Task<ListLinkResult?> DownloadEventStatistic([FromQuery] string userId, [FromQuery] string eventId)
        {
            ListLinkResult? result = null;
            try
            {
                result = await _eventRepository.DownloadEventStatistic(userId, eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return result;

        }

    }
}
