using SUNDAY.DTO.Queue.Requests;
using SUNDAY.DTO.Queue.Results;

namespace SUNDAY.REPOSITORIES.Queue.Interfaces
{
    public interface IEventQueueRepository
    {
        Task<bool> Create(EventQueueRequest request);
        Task<bool> Remove(string userId, string eventQueueId);
        Task<List<EventQueueResult>?> GetManagerEventQueues(string userId, int pageNumber, int numberPerPage);
        Task<List<EventQueueResult>?> GetEventQueues(string eventId, int pageNumber, int numberPerPage);
        Task<int> GetManagerEventQueueCount(string eventId);
        Task<bool> UpdateStatus(string queueId, bool accepted);
    }
}
