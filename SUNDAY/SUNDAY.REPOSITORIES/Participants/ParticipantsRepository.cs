using Google.Cloud.Firestore;
using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.Event;
using SUNDAY.DAL.Models.Participants;
using SUNDAY.DAL.Models.Reservation;
using SUNDAY.DTO.Participant.Requests;
using SUNDAY.DTO.Participant.Results;
using SUNDAY.DTO.Reservation.Requests;
using SUNDAY.REPOSITORIES.Participants.Interfaces;
using SUNDAY.TOOLS.FileConverter.Interfaces;

namespace SUNDAY.REPOSITORIES.Participants
{
    public class ParticipantsRepository : IParticipantsRepository
    {
        private readonly FireStoreDBContext _context;
        private readonly IFileConverterServices _fileConverterServices;
        public ParticipantsRepository(FireStoreDBContext context, IFileConverterServices fileConverterServices)
        {
            _context = context;
            _fileConverterServices = fileConverterServices;
        }
        public async Task<List<ParticipantDocument>?> Create(ReservationRequest reservation,
            string packageName, int? price)
        {
            List<ParticipantDocument>? result = new List<ParticipantDocument>();
            if (reservation != null && reservation.Participants != null && reservation.Participants.Count > 0)
            {
                var participants = reservation.Participants;
                foreach (ParticipantRequest participant in participants)
                {
                    ParticipantDocument doc = new ParticipantDocument()
                    {
                        Id = Guid.NewGuid().ToString(),
                        UserId = reservation.UserId,
                        EventId = reservation.EventId,
                        Name = participant.Name,
                        EmailAddress = participant.EmailAddress,
                        PhoneNumber = participant.PhoneNumber,
                        PricingPackage = reservation.PricingPackage,
                        PackageName = packageName,
                        PackagePrice = price,
                        Paid = price != null && price != 0 ? false : true,
                        InvitationSendMethod = reservation.InvitationSendMethod,
                        InvitationThumbnailLink = string.Empty,
                        CreatedDate = DateTime.Now.ToUniversalTime(),
                        ModifiedDate = DateTime.Now.ToUniversalTime(),
                        Deleted = false
                    };
                    var res = await _context.CreateAsync<ParticipantDocument>("Event Participants", doc);
                    if (res != null)
                    {
                        result.Add(doc);
                    }
                }
            }
            return result;
        }

        public async Task<ListLinkResult?> DownloadParticipantTicket(string participantId)
        {
            ParticipantDocument? result = await _context.GetByIdAsync<ParticipantDocument>("Event Participants", participantId);
            return new ListLinkResult() { DownloadLink = result?.InvitationThumbnailLink };
        }

        public async Task<ListLinkResult> DownloadUserEventAbscentParticipantsFileAsync(string eventId)
        {
            List<ParticipantDocument>? results = await _context.GetByKeywordAsync<ParticipantDocument>("Event Participants", "EventId", eventId);
            List<EventParticipantResult> participants = (from paticipant in results
                                                         where (paticipant.Scanned == false || paticipant.ScannedDate == null) && paticipant.Paid == true
                                                         select new EventParticipantResult()
                                                         {
                                                             EmailAddress = paticipant.EmailAddress,
                                                             PhoneNumber = paticipant.PhoneNumber,
                                                             Name = paticipant.Name,
                                                             Package = paticipant.PackageName,
                                                             Amount = paticipant.PackagePrice,
                                                             Paid = paticipant.Paid,
                                                             ScannedDate = paticipant.ScannedDate,

                                                         }).OrderByDescending(p => p.Name).ToList();
            EventDocument? existingEvent = await _context.GetByIdAsync<EventDocument>("Events", eventId);
            return new ListLinkResult() { DownloadLink = await _fileConverterServices.GenerateParticipantListPdf(participants, existingEvent?.Title!, 2) };
        }

        public async Task<ListLinkResult> DownloadUserEventParticipantsFileAsync(string eventId)
        {
            List<ParticipantDocument>? results = await _context.GetByKeywordAsync<ParticipantDocument>("Event Participants", "EventId", eventId);
            List<EventParticipantResult> participants = (from paticipant in results
                                                         where paticipant.Paid == true
                                                         select new EventParticipantResult()
                                                         {
                                                             EmailAddress = paticipant.EmailAddress,
                                                             PhoneNumber = paticipant.PhoneNumber,
                                                             Name = paticipant.Name,
                                                             Package = paticipant.PackageName,
                                                             Amount = paticipant.PackagePrice,
                                                             Paid = paticipant.Paid,


                                                         }).OrderByDescending(p => p.Name).ToList();
            EventDocument? existingEvent = await _context.GetByIdAsync<EventDocument>("Events", eventId);
            return new ListLinkResult() { DownloadLink = await _fileConverterServices.GenerateParticipantListPdf(participants, existingEvent?.Title!) };
        }


        public async Task<ListLinkResult> DownloadUserEventPresentParticipantsFileAsync(string eventId)
        {
            List<ParticipantDocument>? results = await _context.GetByKeywordAsync<ParticipantDocument>("Event Participants", "EventId", eventId);
            List<EventParticipantResult> participants = (from paticipant in results
                                                         where paticipant.Scanned == true
                                                         select new EventParticipantResult()
                                                         {
                                                             EmailAddress = paticipant.EmailAddress,
                                                             PhoneNumber = paticipant.PhoneNumber,
                                                             Name = paticipant.Name,
                                                             Package = paticipant.PackageName,
                                                             Amount = paticipant.PackagePrice,
                                                             Paid = paticipant.Paid,
                                                             ScannedDate = paticipant.ScannedDate,

                                                         }).OrderByDescending(p => p.Name).ToList();
            EventDocument? existingEvent = await _context.GetByIdAsync<EventDocument>("Events", eventId);
            return new ListLinkResult() { DownloadLink = await _fileConverterServices.GenerateParticipantListPdf(participants, existingEvent?.Title!, 1) };
        }

        public async Task<ParticipantCountResult> GetEventParticipantCountAsync(string eventId)
        {
            List<ParticipantDocument>? results = (from part in await _context.GetByKeywordAsync<ParticipantDocument>("Event Participants", "EventId", eventId)
                                                  where part.Paid == true
                                                  select part).ToList();
            EventDocument? currentEvent = await _context.GetByIdAsync<EventDocument>("Events", eventId);
            return new ParticipantCountResult()
            {
                Present = results!.Where(p => p.Scanned == true).Count(),
                Abscent = DateTime.Parse(currentEvent?.EventEndDate!).Date.AddDays(1) < DateTime.UtcNow.Date
                    ? results!.Where(p => (p.Scanned == false || p.ScannedDate == null) && p.Paid == true).Count()
                    : 0,
                Reserved = results?.Where(p => p.Paid == true).Count() ?? 0,
            };
        }

        public async Task<List<ParticipantResult>>
            GetEventParticipantsByEventCode(string reservationCode)
        {
            List<ParticipantResult> results = new List<ParticipantResult>();
            List<ReservationDocument>? existingReservations = await _context
                .GetByKeywordAsync<ReservationDocument>("Event Reservations", "Code", reservationCode);
            if (existingReservations is not null)
            {
                ReservationDocument? reservation = existingReservations.FirstOrDefault();
                if (reservation is not null && reservation.ReservationParticipants is not null &&
                    reservation.ReservationParticipants.Count > 0)
                {
                    foreach (var participant in reservation.ReservationParticipants)
                    {
                        NewParticipantDocument? existingParticipant = await _context
                            .GetByIdAsync<NewParticipantDocument>("Event Participants", participant.Id!);
                        if (existingParticipant is not null &&
                            existingParticipant.InvitationThumbnailLink?.Length > 0)
                        {
                            results.Add(new ParticipantResult()
                            {
                                EmailAddress = existingParticipant.EmailAddress,
                                PhoneNumber = existingParticipant.PhoneNumber,
                                Name = existingParticipant.Name,
                                TicketLink = existingParticipant.InvitationThumbnailLink,
                            });
                        }
                    }
                }
            }

            return results;
        }

        public async Task<(DateTime?, bool?)> GetParticipantScannedDate(string participantId)
        {
            ParticipantDocument? existingParticipant =
                await _context.GetByIdAsync<ParticipantDocument>("Event Participants", participantId);
            return (existingParticipant?.ScannedDate, existingParticipant?.Paid);
        }

        public async Task<List<EventParticipantResult>> GetUserEventAbscentParticipants(string eventId, int pageNumber, int numberPerPage)
        {
            List<ParticipantDocument>? results = await _context.GetByKeywordAsync<ParticipantDocument>("Event Participants", "EventId", eventId);
            return (from paticipant in results
                    where (paticipant.Scanned == false || paticipant.ScannedDate == null) && paticipant.Paid == true
                    select new EventParticipantResult()
                    {
                        EmailAddress = paticipant.EmailAddress,
                        PhoneNumber = paticipant.PhoneNumber,
                        Name = paticipant.Name,
                        Package = paticipant.PackageName,
                        Amount = paticipant.PackagePrice,
                        Paid = paticipant.Paid,
                    }).OrderByDescending(p => p.Name).ToList();
        }

        public async Task<List<EventParticipantResult>> GetUserEventParticipants(string eventId, int pageNumber, int numberPerPage)
        {
            List<ParticipantDocument>? results = await _context.GetByKeywordAsync<ParticipantDocument>("Event Participants", "EventId", eventId, pageNumber, numberPerPage);
            return (from paticipant in results
                    where paticipant.Paid == true
                    select new EventParticipantResult()
                    {
                        EmailAddress = paticipant.EmailAddress,
                        PhoneNumber = paticipant.PhoneNumber,
                        Name = paticipant.Name,
                        Package = paticipant.PackageName,
                        Amount = paticipant.PackagePrice,
                        Paid = paticipant.Paid,
                    }).OrderByDescending(p => p.Name).ToList();
        }

        public async Task<List<EventParticipantResult>> GetUserEventPresentParticipants(string eventId, int pageNumber, int numberPerPage)
        {
            List<ParticipantDocument>? results = await _context.GetByKeywordAsync<ParticipantDocument>("Event Participants", "EventId", eventId);
            return (from paticipant in results
                    where paticipant.Scanned == true
                    select new EventParticipantResult()
                    {
                        EmailAddress = paticipant.EmailAddress,
                        PhoneNumber = paticipant.PhoneNumber,
                        Name = paticipant.Name,
                        Package = paticipant.PackageName,
                        Amount = paticipant.PackagePrice,
                        Paid = paticipant.Paid,
                        ScannedDate = paticipant.ScannedDate,
                    }).OrderByDescending(p => p.Name).ToList();
        }

        public async Task SetParticipantPresenceOnEvent(string participantId)
        {
            await _context.UpdateFieldsAsync<ParticipantDocument>("Event Participants", participantId, new Dictionary<FieldPath, object>()
                    {
                        { new FieldPath("Scanned"), true },
                        { new FieldPath("ScannedDate"), DateTime.UtcNow }
                    });
        }
    }
}
