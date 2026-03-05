using Google.Cloud.Firestore;
using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.Event;
using SUNDAY.DAL.Models.Pricing;
using SUNDAY.DAL.Models.Queue;
using SUNDAY.DAL.Models.Reservation;
using SUNDAY.DTO.Participant.Results;
using SUNDAY.DTO.Queue.Requests;
using SUNDAY.DTO.Queue.Results;
using SUNDAY.REPOSITORIES.Queue.Interfaces;

namespace SUNDAY.REPOSITORIES.Queue
{
    public class EventQueueRepository(FireStoreDBContext context) : IEventQueueRepository
    {
        private readonly FireStoreDBContext _context = context;


        public async Task<bool> Create(EventQueueRequest request)
        {
            PricingDocument? package = await _context.GetByIdAsync<PricingDocument>("Users Pricing", request.PricingPackage!);
            EventDocument? document = await _context.GetByIdAsync<EventDocument>("Events", request.EventId!);
            int count = 0;
            foreach (var participant in request.Participants!)
            {
                EventQueueDocument newDocument = new EventQueueDocument
                {
                    Id = Guid.NewGuid().ToString(),
                    EventId = request.EventId ?? string.Empty,
                    ReservationCode = request.Code,
                    Event = new()
                    {
                        Id = document?.Id,
                        Title = document?.Title,
                        Category = document?.Category,
                        Thumbnail = document?.EventCoverThumbnail,
                        Address = document?.City + " - " + document?.Address + " - " + document?.Place
                    },
                    EventEndDate = DateTime.Parse(document?.EventEndDate!).ToString("dd MMM yyyy", new System.Globalization.CultureInfo("fr-FR")) + " " +
                    DateTime.Parse(document?.EventEndHour!).ToString("HH:mm", new System.Globalization.CultureInfo("fr-FR")),
                    UserId = request.UserId ?? string.Empty,
                    PackageId = request.PricingPackage ?? string.Empty,
                    Package = new()
                    {
                        Id = package?.Id,
                        Name = package?.Name,
                        Amount = package?.Price
                    },
                    Participant = new Participant
                    {
                        Name = participant.Name,
                        PhoneNumber = participant.PhoneNumber,
                        EmailAddress = participant.EmailAddress
                    },
                    InvitationReceivedMethod = request.InvitationSendMethod ?? new List<string>(),
                    Position = await GetManagerEventQueueCount(request.EventId ?? string.Empty),
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                    Deleted = false
                };
                bool created = await _context.CreateAsync<EventQueueDocument>("Events Queue", newDocument) is not null;
                if (created == true)
                {
                    count = count + 1;
                }
            }
            if (count == 0) return false;
            return true;
        }

        public async Task<List<EventQueueResult>?> GetEventQueues(string eventId, int pageNumber, int numberPerPage)
        {
            List<EventQueueResult>? results = new List<EventQueueResult>();

            List<EventQueueDocument>? existingQueues =
                await _context.GetByKeywordAsync<EventQueueDocument>("Events Queue", "EventId", eventId, pageNumber, numberPerPage)
                .ConfigureAwait(false);
            results = existingQueues?.Select(q => new EventQueueResult
            {
                Id = q.Id!,
                EventName = q.Event?.Title,
                EventThumbnail = q.Event?.Thumbnail,
                Package = q.Package?.Name,
                Price = q.Package?.Amount,
                TotalPrice = q.Package?.Amount,
                Participant = new ParticipantResult
                {
                    Name = q.Participant?.Name,
                    PhoneNumber = q.Participant?.PhoneNumber,
                    EmailAddress = q.Participant?.EmailAddress
                },
                InvitationReceivedMethod = q.InvitationReceivedMethod,
                Position = q.Position,
                Accepted = q.Accepted,
                AddedDate = q.CreatedDate,
                EventEndDate = !string.IsNullOrEmpty(q.EventEndDate) ? DateTime.Parse(q.EventEndDate) : null
            }).ToList();

            return results; ;
        }

        public async Task<int> GetManagerEventQueueCount(string eventId)
        {
            List<EventQueueDocument>? existingQueues =
               await _context.GetByKeywordAsync<EventQueueDocument>("Events Queue", "EventId", eventId);
            if (existingQueues == null || existingQueues.Count == 0) return 0;
            return (from res in existingQueues
                    where
                    res.Accepted == true &&
                    res.SendToDirectAccess == false
                    select res).Count();
        }

        public async Task<List<EventQueueResult>?> GetManagerEventQueues(string userId, int pageNumber, int numberPerPage)
        {
            List<EventQueueResult>? results = new List<EventQueueResult>();

            List<EventQueueDocument>? existingQueues =
                await _context.GetByKeywordAsync<EventQueueDocument>("Events Queue", "UserId", userId, pageNumber, numberPerPage)
                .ConfigureAwait(false);
            results = existingQueues?.Select(q => new EventQueueResult
            {
                Id = q.Id!,
                EventName = q.Event?.Title,
                EventThumbnail = q.Event?.Thumbnail,
                Package = q.Package?.Name,
                Price = q.Package?.Amount,
                TotalPrice = q.Package?.Amount,
                Participant = new ParticipantResult
                {
                    Name = q.Participant?.Name,
                    PhoneNumber = q.Participant?.PhoneNumber,
                    EmailAddress = q.Participant?.EmailAddress
                },
                InvitationReceivedMethod = q.InvitationReceivedMethod,
                Position = q.Position,
                Accepted = q.Accepted,
                AddedDate = q.CreatedDate,
                EventEndDate = !string.IsNullOrEmpty(q.EventEndDate) ? DateTime.Parse(q.EventEndDate) : null
            }).ToList();

            return results; ;
        }

        public async Task<bool> Remove(string userId, string eventQueueId)
        {
            bool deleted = false;

            EventQueueDocument? queueDocument = await _context.GetByIdAsync<EventQueueDocument>("Events Queue", eventQueueId);
            if (queueDocument == null || queueDocument.Deleted)
            {
                return false;
            }
            if (queueDocument.UserId != userId)
            {
                return false;
            }
            deleted = _context.UpdateFieldsAsync<EventQueueDocument>("Events Queue", eventQueueId,
                new Dictionary<FieldPath, object>()
                {
                    { new FieldPath("Deleted"), true }
                }) != null;

            return deleted;
        }

        public async Task<bool> UpdateStatus(string queueId, bool accepted)
        {
            return await _context.UpdateFieldsAsync<EventQueueDocument>("Events Queue", queueId,
                new Dictionary<FieldPath, object>()
                {
                    { new FieldPath("Accepted"), accepted }
                }) != null;
        }
    }
}
