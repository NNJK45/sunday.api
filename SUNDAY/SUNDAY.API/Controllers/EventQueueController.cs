using Hangfire;
using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.Queue.Requests;
using SUNDAY.DTO.Queue.Results;
using SUNDAY.REPOSITORIES.Queue.Interfaces;
using SUNDAY.SECURITY.Validation;

namespace SUNDAY.API.Controllers
{
    [Route("api/queues")]
    [ApiController]
    public class EventQueueController(IEventQueueRepository repository) : ControllerBase
    {
        private readonly IEventQueueRepository _repository = repository;

        [HttpPost("create")]
        [APIKEYValidation]
        public async Task<bool> Create([FromBody] EventQueueRequest request)
        {
            bool created = true;
            try
            {
                BackgroundJob.Enqueue(() => _repository.Create(request));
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
        public async Task<List<EventQueueResult>?> GetManagerEventQueues([FromQuery] string userId,
            [FromQuery] int pageNumber,
            [FromQuery] int numberPerPage)
        {
            List<EventQueueResult>? results = new List<EventQueueResult>();

            try
            {
                results = await _repository.GetManagerEventQueues(userId, pageNumber, numberPerPage);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }

        [HttpGet("manager/event")]
        [APIKEYValidation]
        public async Task<List<EventQueueResult>?> GetEventQueues([FromQuery] string eventId,
            [FromQuery] int pageNumber,
            [FromQuery] int numberPerPage)
        {
            List<EventQueueResult>? results = new List<EventQueueResult>();

            try
            {
                results = await _repository.GetEventQueues(eventId, pageNumber, numberPerPage);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }

        [HttpGet("queues/count")]
        [APIKEYValidation]
        public async Task<int> GetManagerEventQueueCount([FromQuery] string eventId)
        {
            int results = 0;

            try
            {
                results = await _repository.GetManagerEventQueueCount(eventId);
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
           [FromQuery] string queueId)
        {
            bool deleted = false;
            try
            {
                deleted = await _repository.Remove(userId, queueId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return deleted;
        }

        [HttpPut("accepted")]
        public async Task<bool> Accepted(
          [FromQuery] string queueId)
        {
            bool updated = false;
            try
            {
                updated = await _repository.UpdateStatus(queueId, true);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return updated;
        }

        [HttpPut("denied")]
        public async Task<bool> Denied(
          [FromQuery] string queueId)
        {
            bool updated = false;
            try
            {
                updated = await _repository.UpdateStatus(queueId, false);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return updated;
        }

    }
}
