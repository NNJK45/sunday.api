using FirebaseAdmin.Auth;
using Google.Cloud.Firestore;
using Hangfire;
using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.ConnexionsPoints;
using SUNDAY.DAL.Models.Event;
using SUNDAY.DAL.Models.Participants;
using SUNDAY.DAL.Models.Payment;
using SUNDAY.DAL.Models.Pricing;
using SUNDAY.DAL.Models.Reservation;
using SUNDAY.DAL.Models.SalesPoints;
using SUNDAY.DTO.Event.Results;
using SUNDAY.DTO.Images.Results;
using SUNDAY.DTO.Participant.Results;
using SUNDAY.DTO.Pricing.Results;
using SUNDAY.DTO.SalePoint.Results;
using SUNDAY.REPOSITORIES.Events.Interfaces;
using SUNDAY.REPOSITORIES.Paiements.Interfaces;
using SUNDAY.REPOSITORIES.Reservations.Interfaces;
using SUNDAY.REPOSITORIES.Roles.Interfaces;
using SUNDAY.TOOLS.FileConverter.Interfaces;
using SUNDAY.TOOLS.Https.Interfaces;
using SUNDAY.TOOLS.MailsSender.MailsSender.interfaces;
using EventRequest = SUNDAY.DTO.Event.Requests.EventRequest;

namespace SUNDAY.REPOSITORIES.Events
{
    public class EventRepository : IEventRepository
    {
        private readonly FireStoreDBContext _context;
        private readonly IMailsSenderService _mailsSenderService;
        private readonly IHttpsUtilsServices _httpsUtilsService;
        private readonly IRoleRepository _roleRepository;
        private readonly IFileConverterServices _fileConverterServices;
        public EventRepository(FireStoreDBContext context,
            IMailsSenderService mailsSenderService,
            IReservationRepository reservationRepository,
            IPaymentsRepository paymentRepository,
            IHttpsUtilsServices httpsUtilsServices,
            IRoleRepository roleRepository,
            IFileConverterServices fileConverterServices
            )
        {
            _context = context;
            _mailsSenderService = mailsSenderService;
            _httpsUtilsService = httpsUtilsServices;
            _roleRepository = roleRepository;
            _fileConverterServices = fileConverterServices;
        }

        public async Task<bool> Create(EventRequest newEvent)
        {
            EventDocument newEventDocument = new EventDocument()
            {
                Id = Guid.NewGuid().ToString(),
                UserId = newEvent.UserId,
                Title = newEvent.Title,
                EventCoverThumbnail = newEvent.EventCoverThumbnail?.Length > 0 ? newEvent.EventCoverThumbnail : await this.GetEventDefaultImageBaseOnCategory(newEvent.Category!.Replace("/", "") + ".jpg"),
                EventThumbnail = newEvent.EventThumbnail,
                OtherThumbnail = newEvent.OtherThumbnail,
                Description = newEvent.Description,
                Category = newEvent.Category,
                Address = newEvent.Address,
                Place = newEvent.Place,
                City = newEvent.City,
                EventPricingPackage = newEvent.EventPricingPackage,
                EventSalePoint = newEvent.EventSalesPoints,
                EventConnexionPoint = newEvent.EventConnexionsPoints,
                EventStartDate = newEvent.EventStartDate.ToShortDateString(),
                EventEndDate = newEvent.EventEndDate.ToShortDateString(),
                EventStartHour = newEvent.EventStartHour.ToShortTimeString(),
                EventEndHour = newEvent.EventEndHour.ToShortTimeString(),
                ParticipantCount = newEvent.ParticipantCount,
                AvaillablePlace = newEvent.ParticipantCount,
                TotalParticipants = 0,
                IsPrivate = newEvent.IsPrivate,
                OnLine = newEvent.OnLine,
                OnLineMeetUrl = newEvent.OnLineMeetUrl,
                EventTicketCanBeSelled = newEvent.EventTicketCanBeSelled,
                EventQueueAccepted = newEvent.EventQueueAccepted,
                Finished = false,
                CreatedDate = DateTime.Now.ToUniversalTime(),
                ModifiedDate = DateTime.Now.ToUniversalTime(),
                Deleted = false,

            };
            bool created = await _context.CreateAsync("Events", newEventDocument) != null;
            if (created == true)
            {
                UserRecord user = await FirebaseAuth.DefaultInstance.GetUserAsync(newEvent.UserId);
                BackgroundJob.Enqueue(() =>
                _mailsSenderService.SendDiffusionEventEmailTemplate("french", user.DisplayName, newEvent.Title!,
                        newEvent.EventStartDate.ToString("dd MMM yyyy", new System.Globalization.CultureInfo("fr-FR")) + " " + newEvent.EventStartHour.Hour + ":" + newEvent.EventStartHour.Minute,
                        newEvent.EventEndDate.ToString("dd MMM yyyy", new System.Globalization.CultureInfo("fr-FR")) + " " + newEvent.EventEndHour.Hour + ":" + newEvent.EventEndHour.Minute,
                        newEvent.City + " " + newEvent.Address + " " + newEvent.Place,
                        user.Email, true));

                BackgroundJob.Enqueue(() => _roleRepository.UpdateUserRole(user.Uid));

            }
            return created;
        }

        public Task<EventResult> Get(string eventId)
        {
            throw new NotImplementedException();
        }

        public async Task<List<EventResult>?> GetUserEvents(string userId, int pageNumber, int numberPerPage)
        {
            int skip = pageNumber * numberPerPage - numberPerPage;
            List<EventDocument>? results = await _context.GetByKeywordAsync<EventDocument>("Events", "UserId", userId);

            List<EventResult>? events = (from ev in results
                                         where ev.UserId == userId && ev.Deleted == false
                                         orderby ev.CreatedDate descending
                                         select new EventResult()
                                         {
                                             Id = ev.Id,
                                             UserId = ev.UserId,
                                             Title = ev.Title,
                                             EventCoverThumbnail = ev.EventCoverThumbnail,
                                             EventThumbnail = ev.EventThumbnail,
                                             Description = ev.Description,
                                             Category = ev.Category,
                                             Address = ev.Address,
                                             City = ev.City,
                                             Place = ev.Place,
                                             IsPrivate = ev.IsPrivate,
                                             OnLine = ev.OnLine,
                                             EventStartDate = DateTime.Parse(ev.EventStartDate!),
                                             EventEndDate = DateTime.Parse(ev.EventEndDate!),
                                             EventStartHour = DateTime.Parse(ev.EventStartHour!),
                                             EventEndHour = DateTime.Parse(ev.EventEndHour!),
                                             ParticipantCount = ev.ParticipantCount,
                                             AvaillablePlace = ev?.AvaillablePlace != null ? ev.AvaillablePlace : ev.ParticipantCount,
                                             TotalParticipants = ev?.TotalParticipants != null && ev?.TotalParticipants != 0 ? ev.TotalParticipants : 0,
                                             CreatedDate = ev.CreatedDate
                                         }).Skip(skip).Take(numberPerPage).ToList();
            return events;
        }

        public async Task<List<EventResult>?> GetPublicEvents(int pageNumber, int numberPerPage)
        {
            int skip = pageNumber * numberPerPage - numberPerPage;
            List<EventDocument>? results = await _context.GetByKeywordAsync<EventDocument>("Events", "IsPrivate", false);


            List<EventResult>? events = (from ev in results
                                         where ev.Deleted == false && DateOnly.FromDateTime(DateTime.Parse(ev.EventEndDate!)) >= DateOnly.FromDateTime(DateTime.UtcNow)
                                         select new EventResult()
                                         {
                                             Id = ev.Id,
                                             UserId = ev.UserId,
                                             Title = ev.Title,
                                             EventCoverThumbnail = ev.EventCoverThumbnail,
                                             EventThumbnail = ev.EventThumbnail,
                                             Description = ev.Description,
                                             Category = ev.Category,
                                             Address = ev.Address,
                                             City = ev.City,
                                             Place = ev.Place,
                                             IsPrivate = ev.IsPrivate,
                                             OnLine = ev.OnLine,
                                             EventStartDate = DateTime.Parse(ev.EventStartDate!),
                                             EventEndDate = DateTime.Parse(ev.EventEndDate!),
                                             EventStartHour = DateTime.Parse(ev.EventStartHour!),
                                             EventEndHour = DateTime.Parse(ev.EventEndHour!),
                                             ParticipantCount = ev.ParticipantCount,
                                             AvaillablePlace = ev?.AvaillablePlace ?? ev.ParticipantCount,
                                             TotalParticipantsEnQueue = ev?.TotalParticipantsEnQueue ?? 0,
                                             TotalParticipants = ev?.TotalParticipants != null && ev?.TotalParticipants != 0 ? ev.TotalParticipants : 0,
                                             EventTicketCanBeSelled = ev.EventTicketCanBeSelled,
                                             EventQueueAccepted = ev.EventQueueAccepted,
                                             CreatedDate = ev.CreatedDate

                                         }).OrderBy(e => e.EventStartDate).Skip(skip).Take(numberPerPage).ToList();
            return events;
        }

        public async Task<List<EventResult>?> GetPublicIncomingEvents(int pageNumber, int numberPerPage)
        {
            int skip = pageNumber * numberPerPage - numberPerPage;
            List<EventDocument>? results = await _context.GetByKeywordAsync<EventDocument>("Events", "IsPrivate", false);


            List<EventResult>? events = (from ev in results
                                         where ev.Deleted == false &&
                                         DateTime.Parse(ev.EventStartDate! + " " + ev.EventStartHour!) >= DateTime.UtcNow
                                         select new EventResult()
                                         {
                                             Id = ev.Id,
                                             UserId = ev.UserId,
                                             Title = ev.Title,
                                             EventCoverThumbnail = ev.EventCoverThumbnail,
                                             EventThumbnail = ev.EventThumbnail,
                                             Description = ev.Description,
                                             Category = ev.Category,
                                             Address = ev.Address,
                                             City = ev.City,
                                             Place = ev.Place,
                                             IsPrivate = ev.IsPrivate,
                                             OnLine = ev.OnLine,
                                             EventStartDate = DateTime.Parse(ev.EventStartDate!),
                                             EventEndDate = DateTime.Parse(ev.EventEndDate!),
                                             EventStartHour = DateTime.Parse(ev.EventStartHour!),
                                             EventEndHour = DateTime.Parse(ev.EventEndHour!),
                                             ParticipantCount = ev.ParticipantCount,
                                             AvaillablePlace = ev?.AvaillablePlace != null ? ev.AvaillablePlace : ev.ParticipantCount,
                                             TotalParticipantsEnQueue = ev?.TotalParticipantsEnQueue ?? 0,
                                             TotalParticipants = ev?.TotalParticipants != null && ev?.TotalParticipants != 0 ? ev.TotalParticipants : 0,
                                             EventTicketCanBeSelled = ev.EventTicketCanBeSelled,
                                             EventQueueAccepted = ev.EventQueueAccepted,
                                             CreatedDate = ev.CreatedDate,

                                         }).OrderBy(e => e.EventStartDate).Skip(skip).Take(numberPerPage).ToList();
            return events;
        }

        public async Task<List<EventResult>?> GetPublicPendingEvents(int pageNumber, int numberPerPage)
        {
            int skip = pageNumber * numberPerPage - numberPerPage;
            List<EventDocument>? results = await _context.GetByKeywordAsync<EventDocument>("Events", "IsPrivate", false);
            List<EventResult>? events = default;
            events = (from ev in results
                      where ev.Deleted == false &&
                      DateTime.Parse(ev.EventStartDate! + " " + ev.EventStartHour!) <= DateTime.UtcNow &&
                      DateTime.Parse(ev.EventEndDate! + " " + ev.EventEndHour!) >= DateTime.UtcNow
                      select new EventResult()
                      {
                          Id = ev.Id,
                          UserId = ev.UserId,
                          Title = ev.Title,
                          EventCoverThumbnail = ev.EventCoverThumbnail,
                          EventThumbnail = ev.EventThumbnail,
                          Description = ev.Description,
                          Category = ev.Category,
                          Address = ev.Address,
                          City = ev.City,
                          Place = ev.Place,
                          IsPrivate = ev.IsPrivate,
                          OnLine = ev.OnLine,
                          EventStartDate = DateTime.Parse(ev.EventStartDate!),
                          EventEndDate = DateTime.Parse(ev.EventEndDate!),
                          EventStartHour = DateTime.Parse(ev.EventStartHour!),
                          EventEndHour = DateTime.Parse(ev.EventEndHour!),
                          ParticipantCount = ev.ParticipantCount,
                          AvaillablePlace = ev?.AvaillablePlace != null ? ev.AvaillablePlace : ev.ParticipantCount,
                          TotalParticipantsEnQueue = ev?.TotalParticipantsEnQueue ?? 0,
                          TotalParticipants = ev?.TotalParticipants != null && ev?.TotalParticipants != 0 ? ev.TotalParticipants : 0,
                          EventTicketCanBeSelled = ev.EventTicketCanBeSelled,
                          EventQueueAccepted = ev.EventQueueAccepted,
                          CreatedDate = ev.CreatedDate,

                      }).OrderBy(e => e.EventStartDate).Skip(skip).Take(numberPerPage).ToList();

            return events;
        }


        public async Task<List<EventResult>?> Search(string key, int pageNumber, int numberPerPage)
        {
            int skip = pageNumber * numberPerPage - numberPerPage;
            List<EventDocument>? results = await _context.GetByKeywordAsync<EventDocument>("Events", "IsPrivate", false);

            List<EventResult>? events = (from ev in results
                                         where ev.Deleted == false && DateTime.Parse(ev.EventEndDate!) >= DateTime.UtcNow &&
                                         (ev.Title!.ToLower().Contains(key.ToLower()) ||
                                         ev.Category!.ToLower().Contains(key.ToLower()) ||
                                         ev.Description!.ToLower().Contains(key.ToLower()))
                                         select new EventResult()
                                         {
                                             Id = ev.Id,
                                             UserId = ev.UserId,
                                             Title = ev.Title,
                                             EventCoverThumbnail = ev.EventCoverThumbnail,
                                             EventThumbnail = ev.EventThumbnail,
                                             Description = ev.Description,
                                             Category = ev.Category,
                                             Address = ev.Address,
                                             City = ev.City,
                                             Place = ev.Place,
                                             IsPrivate = ev.IsPrivate,
                                             OnLine = ev.OnLine,
                                             EventStartDate = DateTime.Parse(ev.EventStartDate!),
                                             EventEndDate = DateTime.Parse(ev.EventEndDate!),
                                             EventStartHour = DateTime.Parse(ev.EventStartHour!),
                                             EventEndHour = DateTime.Parse(ev.EventEndHour!),
                                             ParticipantCount = ev.ParticipantCount,
                                             AvaillablePlace = ev?.AvaillablePlace != null ? ev.AvaillablePlace : ev.ParticipantCount,
                                             TotalParticipantsEnQueue = ev?.TotalParticipantsEnQueue ?? 0,
                                             TotalParticipants = ev?.TotalParticipants != null && ev?.TotalParticipants != 0 ? ev.TotalParticipants : 0,
                                             EventTicketCanBeSelled = ev.EventTicketCanBeSelled,
                                             EventQueueAccepted = ev.EventQueueAccepted,
                                             CreatedDate = ev.CreatedDate,

                                         }).OrderBy(e => e.EventStartDate).Skip(skip).Take(numberPerPage).ToList();
            return events;
        }

        public async Task<List<EventResult>?> GetEventsByCategory(string categoryName, int pageNumber, int numberPerPage)
        {
            int skip = pageNumber * numberPerPage - numberPerPage;
            List<EventDocument>? results = await _context.GetByKeywordAsync<EventDocument>("Events", "IsPrivate", false);

            List<EventResult>? events = (from ev in results
                                         where ev.Deleted == false &&
                                         DateTime.Parse(ev.EventEndDate!) >= DateTime.UtcNow &&
                                         ev.Category!.ToLower().Contains(categoryName.ToLower())
                                         select new EventResult()
                                         {
                                             Id = ev.Id,
                                             UserId = ev.UserId,
                                             Title = ev.Title,
                                             EventCoverThumbnail = ev.EventCoverThumbnail,
                                             EventThumbnail = ev.EventThumbnail,
                                             Description = ev.Description,
                                             Category = ev.Category,
                                             Address = ev.Address,
                                             City = ev.City,
                                             Place = ev.Place,
                                             IsPrivate = ev.IsPrivate,
                                             OnLine = ev.OnLine,
                                             EventStartDate = DateTime.Parse(ev.EventStartDate!),
                                             EventEndDate = DateTime.Parse(ev.EventEndDate!),
                                             EventStartHour = DateTime.Parse(ev.EventStartHour!),
                                             EventEndHour = DateTime.Parse(ev.EventEndHour!),
                                             ParticipantCount = ev.ParticipantCount,
                                             AvaillablePlace = ev?.AvaillablePlace != null ? ev.AvaillablePlace : ev.ParticipantCount,
                                             TotalParticipantsEnQueue = ev?.TotalParticipantsEnQueue ?? 0,
                                             TotalParticipants = ev?.TotalParticipants != null && ev?.TotalParticipants != 0 ? ev.TotalParticipants : 0,
                                             EventTicketCanBeSelled = ev.EventTicketCanBeSelled,
                                             EventQueueAccepted = ev.EventQueueAccepted,
                                             CreatedDate = ev.CreatedDate,

                                         }).OrderBy(e => e.EventStartDate).Skip(skip).Take(numberPerPage).ToList();
            return events;
        }

        public async Task<bool> Remove(string userId, string eventId)
        {
            bool deleted = false;
            EventDocument? existingEvent = await _context.GetByIdAsync<EventDocument>("Events", eventId);
            if (existingEvent != null)
            {
                if (existingEvent.UserId == userId)
                {
                    if (DateTime.Parse(existingEvent.EventEndDate!) >= DateTime.UtcNow)
                    {
                        List<ReservationDocument>? existingReservations = await _context.GetByKeywordAsync<ReservationDocument>("Event Reservations", "EventId", existingEvent.Id!);
                        if (existingReservations != null && existingReservations.Count > 0)
                        {
                            int count = 0;
                            foreach (ReservationDocument reservation in existingReservations)
                            {
                                if (reservation.Paid == false)
                                {
                                    List<PaymentDocument>? existingPaiements = await _context.GetByKeywordAsync<PaymentDocument>("Payments",
                                        "AppTransactionReference", reservation.Code!);
                                    if (existingPaiements != null && existingPaiements.Count > 0)
                                    {
                                        PaymentDocument? paiement = existingPaiements.FirstOrDefault();
                                        if (paiement != null && paiement.Paid == true)
                                        {
                                            count++;
                                        }
                                    }

                                }
                            }
                            if (count == 0)
                            {
                                deleted = _context.UpdateFieldsAsync<EventDocument>("Events", eventId, new Dictionary<Google.Cloud.Firestore.FieldPath, object>()
                                            {
                                                { new FieldPath("Deleted"), true }
                                            }) != null;
                            }
                        }
                        else
                        {
                            deleted = _context.UpdateFieldsAsync<EventDocument>("Events", eventId, new Dictionary<Google.Cloud.Firestore.FieldPath, object>()
                                            {
                                                { new FieldPath("Deleted"), true }
                                            }) != null;
                        }
                    }
                    else
                    {
                        deleted = _context.UpdateFieldsAsync<EventDocument>("Events", eventId, new Dictionary<Google.Cloud.Firestore.FieldPath, object>()
                                            {
                                                { new FieldPath("Deleted"), true }
                                            }) != null;
                    }
                }
            }

            if (deleted)
            {
                UserRecord user = await FirebaseAuth.DefaultInstance.GetUserAsync(userId);
                BackgroundJob.Enqueue(() => _mailsSenderService.SendEndDiffusionEventEmailTemplate("french",
                    user.DisplayName, existingEvent!.Title!, existingEvent.EventCoverThumbnail!, user.Email));
            }

            return deleted;
        }

        public async Task<bool> Update(EventRequest newEvent)
        {
            bool updated = false;
            EventDocument? doc = await _context.GetByIdAsync<EventDocument>("Events", newEvent.Id!);
            double available = 0;
            if (doc != null)
            {
                available = newEvent.ParticipantCount > doc.TotalParticipants ?
                    newEvent.ParticipantCount - doc.TotalParticipants : 0;


                Dictionary<FieldPath, object> updatedEvent = new Dictionary<FieldPath, object>()
            {
                {new FieldPath("Title"), newEvent.Title!},
                {new FieldPath("Category"), newEvent.Category! },
                {new FieldPath("Description"), newEvent.Description!},
                {new FieldPath("EventThumbnail"), newEvent.EventThumbnail! },
                {new FieldPath("EventCoverThumbnail"), newEvent.EventCoverThumbnail! },
                {new FieldPath("OtherThumbnail"), newEvent.OtherThumbnail! },
                {new FieldPath("ParticipantCount"), newEvent.ParticipantCount },
                {new FieldPath("AvaillablePlace"), available },
                {new FieldPath("EventTicketCanBeSelled"), newEvent.EventTicketCanBeSelled },
                {new FieldPath("EventQueueAccepted"), newEvent.EventQueueAccepted },
                {new FieldPath("IsPrivate"), newEvent.IsPrivate },
                {new FieldPath("ModifiedDate"), DateTime.UtcNow.ToUniversalTime() }
            };

                List<ReservationDocument>? existingReservations = await _context.GetByKeywordAsync<ReservationDocument>("Event Reservations", "EventId", newEvent.Id!);
                if (existingReservations != null && existingReservations.Count > 0)
                {
                    int count = 0;
                    foreach (ReservationDocument reservation in existingReservations)
                    {
                        if (reservation.Paid == false)
                        {
                            List<PaymentDocument>? existingPaiements = await _context.GetByKeywordAsync<PaymentDocument>("Payments",
                                "AppTransactionReference", reservation.Code!);
                            if (existingPaiements != null && existingPaiements.Count > 0)
                            {
                                PaymentDocument? paiement = existingPaiements.FirstOrDefault();
                                if (paiement != null && paiement.Paid == true)
                                {
                                    count++;
                                }
                            }

                        }
                    }
                    if (count == 0)
                    {
                        updatedEvent.Add(new FieldPath("Address"), newEvent.Address!);
                        updatedEvent.Add(new FieldPath("Place"), newEvent.Place!);
                        updatedEvent.Add(new FieldPath("City"), newEvent.City!);
                        updatedEvent.Add(new FieldPath("OnLine"), newEvent.OnLine!);
                        updatedEvent.Add(new FieldPath("OnLineMeetUrl"), newEvent.OnLineMeetUrl!);
                        updatedEvent.Add(new FieldPath("EventPricingPackage"), newEvent.EventPricingPackage!);
                        updatedEvent.Add(new FieldPath("EventSalePoint"), newEvent.EventSalesPoints!);
                        updatedEvent.Add(new FieldPath("EventConnexionPoint"), newEvent.EventConnexionsPoints!);
                        updatedEvent.Add(new FieldPath("EventStartDate"), newEvent.EventStartDate!.ToShortDateString());
                        updatedEvent.Add(new FieldPath("EventStartHour"), newEvent.EventStartHour!.ToShortTimeString());
                        updatedEvent.Add(new FieldPath("EventEndDate"), newEvent.EventEndDate!.ToShortDateString());
                        updatedEvent.Add(new FieldPath("EventEndHour"), newEvent.EventEndHour!.ToShortTimeString());
                    }
                }
                else
                {
                    updatedEvent.Add(new FieldPath("Address"), newEvent.Address!);
                    updatedEvent.Add(new FieldPath("Place"), newEvent.Place!);
                    updatedEvent.Add(new FieldPath("City"), newEvent.City!);
                    updatedEvent.Add(new FieldPath("OnLine"), newEvent.OnLine!);
                    updatedEvent.Add(new FieldPath("OnLineMeetUrl"), newEvent.OnLineMeetUrl!);
                    updatedEvent.Add(new FieldPath("EventPricingPackage"), newEvent.EventPricingPackage!);
                    updatedEvent.Add(new FieldPath("EventSalePoint"), newEvent.EventSalesPoints!);
                    updatedEvent.Add(new FieldPath("EventConnexionPoint"), newEvent.EventConnexionsPoints!);
                    updatedEvent.Add(new FieldPath("EventStartDate"), newEvent.EventStartDate!.ToShortDateString());
                    updatedEvent.Add(new FieldPath("EventStartHour"), newEvent.EventStartHour!.ToShortTimeString());
                    updatedEvent.Add(new FieldPath("EventEndDate"), newEvent.EventEndDate!.ToShortDateString());
                    updatedEvent.Add(new FieldPath("EventEndHour"), newEvent.EventEndHour!.ToShortTimeString());

                }

                updated = _context.UpdateFieldsAsync<EventDocument>("Events", newEvent.Id!, updatedEvent) != null;
                if (updated == true)
                {
                    UserRecord user = await FirebaseAuth.DefaultInstance.GetUserAsync(newEvent.UserId);
                    BackgroundJob.Enqueue(() => _mailsSenderService.SendDiffusionEventEmailTemplate("french", user.DisplayName, newEvent.Title!,
                        newEvent.EventStartDate.ToString("dd MMM yyyy", new System.Globalization.CultureInfo("fr-FR")) + " " + newEvent.EventStartHour.Hour + ":" + newEvent.EventStartHour.Minute,
                        newEvent.EventEndDate.ToString("dd MMM yyyy", new System.Globalization.CultureInfo("fr-FR")) + " " + newEvent.EventEndHour.Hour + ":" + newEvent.EventEndHour.Minute,
                        newEvent.City + " " + newEvent.Address + " " + newEvent.Place,
                        user.Email, false));
                }
            }


            return updated;
        }

        public async Task<EventResult?> GetEvent(string eventId)
        {
            EventDocument? ev = await _context.GetByIdAsync<EventDocument>("Events", eventId);
            return new EventResult()
            {
                Id = ev?.Id,
                UserId = ev?.UserId,
                Title = ev?.Title,
                EventCoverThumbnail = ev?.EventCoverThumbnail,
                EventThumbnail = ev?.EventThumbnail,
                Description = ev?.Description,
                Category = ev?.Category,
                Address = ev?.Address,
                City = ev?.City,
                Place = ev?.Place,
                IsPrivate = ev!.IsPrivate,
                OnLine = ev.OnLine,
                EventStartDate = DateTime.Parse(ev.EventStartDate!),
                EventEndDate = DateTime.Parse(ev.EventEndDate!),
                EventStartHour = DateTime.Parse(ev.EventStartHour!),
                EventEndHour = DateTime.Parse(ev.EventEndHour!),
                ParticipantCount = ev?.AvaillablePlace == null || ev?.TotalParticipants == null ? ev!.ParticipantCount : ev.AvaillablePlace,
                EventTicketCanBeSelled = ev.EventTicketCanBeSelled,
                EventQueueAccepted = ev.EventQueueAccepted,
                CreatedDate = ev.CreatedDate,
            };
        }

        public async Task<EventResultDetails?> GetEventDetails(string eventId)
        {
            EventDocument? ev = await _context.GetByIdAsync<EventDocument>("Events", eventId);
            return new EventResultDetails()
            {
                Id = ev?.Id,
                Description = ev?.Description,
                Address = ev?.Address,
                City = ev?.City,
                Place = ev?.Place,
                OnLine = ev!.OnLine,
                EventStartDate = DateTime.Parse(ev.EventStartDate!),
                EventEndDate = DateTime.Parse(ev.EventEndDate!),
                EventStartHour = DateTime.Parse(ev.EventStartHour!),
                EventEndHour = DateTime.Parse(ev.EventEndHour!),
                EventQueueAccepted = ev.EventQueueAccepted

            };
        }

        public async Task<EventResultSummary?> GetEventSummary(string eventId)
        {
            EventDocument? ev = await _context.GetByIdAsync<EventDocument>("Events", eventId);
            return new EventResultSummary()
            {
                Id = ev!.Id,
                Title = ev.Title,
                EventCoverThumbnail = ev.EventCoverThumbnail,
                EventThumbnail = ev.EventThumbnail,
                Description = ev.Description,
                Category = ev.Category,
                OnLine = ev.OnLine,
                EventStartDate = DateTime.Parse(ev.EventStartDate!),
                EventStartHour = DateTime.Parse(ev.EventStartHour!),
            };
        }

        public async Task<EventToUpdatedResult> GetEventToUpdated(string eventId)
        {
            EventToUpdatedResult? result = null;
            List<PricingResults> pricings = new List<PricingResults>();
            List<SalePointResult> points = new List<SalePointResult>();
            List<ConnexionPointResult> cpoints = new List<ConnexionPointResult>();
            EventDocument? existingEvent = await _context.GetByIdAsync<EventDocument>("Events", eventId);
            if (existingEvent != null)
            {

                foreach (string id in existingEvent.EventPricingPackage!)
                {
                    PricingDocument? current = await _context.GetByIdAsync<PricingDocument>("Users Pricing", id);
                    if (current != null && current.Deleted == false)
                        pricings.Add(new PricingResults()
                        {
                            Id = current?.Id,
                            Name = current?.Name,
                            Icon = current?.Icon,
                            Color = current?.Color,
                            Price = current?.Price,
                            Description = current?.Description,
                        });
                }

                if (existingEvent.EventSalePoint != null)
                    foreach (string id in existingEvent.EventSalePoint)
                    {
                        SalesPointsDocument? current = await _context.GetByIdAsync<SalesPointsDocument>("Sales Points", id);
                        if (current != null && current.Deleted == false)
                            points.Add(new SalePointResult()
                            {
                                Id = current?.Id,
                                Name = current?.Name,
                                Address = current?.Address,
                                Place = current?.Place,
                                City = current?.City,
                            });
                    }

                if (existingEvent.EventConnexionPoint != null)
                    foreach (string id in existingEvent.EventConnexionPoint)
                    {
                        ConnexionPointDocument? current = await _context.GetByIdAsync<ConnexionPointDocument>("Connexions Points", id);
                        if (current != null && current.Deleted == false)
                            cpoints.Add(new ConnexionPointResult()
                            {
                                Id = current?.Id,
                                Name = current?.Name,
                                Address = current?.Address,
                                Place = current?.Place,
                                City = current?.City,
                            });
                    }

            }

            return result = new EventToUpdatedResult()
            {
                Id = existingEvent!.Id,
                UserId = existingEvent!.UserId,
                Title = existingEvent!.Title,
                EventCoverThumbnail = existingEvent!.EventCoverThumbnail,
                EventThumbnail = existingEvent!.EventThumbnail,
                Description = existingEvent!.Description,
                Packages = pricings,
                SalesPoints = points,
                ConnexionsPoints = cpoints,
                Category = existingEvent!.Category,
                Address = existingEvent!.Address,
                City = existingEvent!.City,
                Place = existingEvent!.Place,
                IsPrivate = existingEvent!.IsPrivate,
                OnLine = existingEvent!.OnLine,
                OnLineMeetUrl = existingEvent!.OnLineMeetUrl,
                EventStartDate = DateTime.Parse(existingEvent.EventStartDate!),
                EventEndDate = DateTime.Parse(existingEvent.EventEndDate!),
                EventStartHour = DateTime.Parse(existingEvent.EventStartHour!),
                EventEndHour = DateTime.Parse(existingEvent.EventEndHour!),
                ParticipantCount = existingEvent.ParticipantCount,
                EventTicketCanBeSelled = existingEvent!.EventTicketCanBeSelled,
                EventQueueAccepted = existingEvent.EventQueueAccepted,
                CreatedDate = existingEvent.CreatedDate,
            };
        }

        private async Task<string> GetEventDefaultImageBaseOnCategory(string category)
        {
            string url = "";
            FirebaseStorageImageResult? result = await _httpsUtilsService.GetBySingle<FirebaseStorageImageResult>($"https://firebasestorage.googleapis.com/v0/b/sunday-80a20.appspot.com/o/Categories%2F{category}");
            if (result != null)
                url = $"https://firebasestorage.googleapis.com/v0/b/sunday-80a20.appspot.com/o/Categories%2F{category}?alt=media&token=" + result.downloadTokens;

            return url;
        }

        public async Task<List<EventOptionResult>?> GetUserOptionEvents(string userId)
        {

            List<EventDocument>? results = await _context.GetByKeywordAsync<EventDocument>("Events", "UserId", userId);

            List<EventOptionResult>? events = (from ev in results
                                               where ev.UserId == userId && ev.Deleted == false
                                               orderby ev.EventStartDate ascending
                                               select new EventOptionResult()
                                               {
                                                   Id = ev.Id,
                                                   Title = ev.Title,
                                                   Thumbnail = ev.EventCoverThumbnail,
                                                   Logo = ev.EventThumbnail,
                                               }).ToList();
            return events;
        }


        public async Task<List<EventResult>?> FilterPublicEvents(string? title, string? category, bool pending, bool incomming, int pageNumber, int numberPerPage)
        {
            int skip = pageNumber * numberPerPage - numberPerPage;
            List<EventDocument>? results = await _context.GetByKeywordAsync<EventDocument>("Events", "IsPrivate", false);
            if (results is null)
                return null;

            results = (from ev in results
                       where ev.Deleted == false && DateTime.Parse(ev.EventEndDate!) >= DateTime.UtcNow
                       select ev).ToList();

            if (!string.IsNullOrEmpty(title))
                results = (from ev in results
                           where (ev.Title!.ToLower().Contains(title.ToLower()) ||
                           ev.Description!.ToLower().Contains(title.ToLower()))
                           select ev).ToList();

            if (!string.IsNullOrEmpty(category))
                results = (from ev in results
                           where ev.Category!.ToLower().Contains(category.ToLower())
                           select ev).ToList();

            if (pending == true)
                results = (from ev in results
                           where DateTime.Parse(ev.EventStartDate! + " " + ev.EventStartHour!) <= DateTime.UtcNow &&
                          DateTime.Parse(ev.EventEndDate! + " " + ev.EventEndHour!) >= DateTime.UtcNow
                           select ev).ToList();

            if (incomming == true)
                results = (from ev in results
                           where DateTime.Parse(ev.EventStartDate! + " " + ev.EventStartHour!) >= DateTime.UtcNow
                           select ev).ToList();

            return (from ev in results
                    select new EventResult()
                    {
                        Id = ev.Id,
                        UserId = ev.UserId,
                        Title = ev.Title,
                        EventCoverThumbnail = ev.EventCoverThumbnail,
                        EventThumbnail = ev.EventThumbnail,
                        Description = ev.Description,
                        Category = ev.Category,
                        Address = ev.Address,
                        City = ev.City,
                        Place = ev.Place,
                        IsPrivate = ev.IsPrivate,
                        OnLine = ev.OnLine,
                        EventStartDate = DateTime.Parse(ev.EventStartDate!),
                        EventEndDate = DateTime.Parse(ev.EventEndDate!),
                        EventStartHour = DateTime.Parse(ev.EventStartHour!),
                        EventEndHour = DateTime.Parse(ev.EventEndHour!),
                        ParticipantCount = ev.ParticipantCount,
                        AvaillablePlace = ev?.AvaillablePlace != null ? ev.AvaillablePlace : ev.ParticipantCount,
                        TotalParticipantsEnQueue = ev?.TotalParticipantsEnQueue ?? 0,
                        TotalParticipants = ev?.TotalParticipants != null && ev?.TotalParticipants != 0 ? ev.TotalParticipants : 0,
                        EventTicketCanBeSelled = ev.EventTicketCanBeSelled,
                        EventQueueAccepted = ev.EventQueueAccepted,
                        CreatedDate = ev.CreatedDate,
                    }
                      ).ToList().OrderBy(e => e.EventStartDate).Skip(skip).Take(numberPerPage).ToList();
        }

        public async Task<EventCountResult?> GetEventCount(string eventId)
        {
            EventDocument? existingEvent = await _context.GetByIdAsync<EventDocument>("Events", eventId);
            return new EventCountResult()
            {
                TotalParticipants = existingEvent?.TotalParticipants != null && existingEvent?.TotalParticipants != 0 ? existingEvent!.TotalParticipants : 0,
                AvaillablePlace = existingEvent?.AvaillablePlace != null && existingEvent?.AvaillablePlace != 0 ? existingEvent!.AvaillablePlace : existingEvent!.ParticipantCount,
                ParticipantCount = existingEvent.ParticipantCount,
            };
        }

        public async Task<double?> GetUserTotalRevenueByEvent(string userId, string eventId)
        {
            double? totalRevenue = null;
            List<ReservationDocument>? reservations = await _context.GetByKeywordAsync<ReservationDocument>("Event Reservations", "EventManager", userId);
            if (reservations != null && reservations.Any())
            {
                double revenu = (double)(from res in reservations
                                         where res?.ReservationEvent?.Id == eventId && res.Paid == true
                                         select res)?.ToList()?.Sum(r => r?.TotalAmount)!;

                double com = revenu * 8 / 100;
                totalRevenue = revenu - com;
            }

            return totalRevenue;
        }

        public async Task<double?> GetUserTotalDonationByEvent(string userId, string eventId)
        {
            double? totalRevenue = null;
            List<FundPaymentDocument>? funds = await _context.GetByKeywordAsync<FundPaymentDocument>("Fund Payments", "EventId", eventId);
            if (funds != null && funds.Any())
            {
                double revenu = (double)(from res in funds
                                         where res?.UserId == userId && res.Paid == true
                                         select res)?.ToList()?.Sum(r => r?.TransactionAmount)!;

                //double com = revenu * 8 / 100;
                //totalRevenue = revenu - com;
                totalRevenue = revenu;
            }

            return totalRevenue;
        }


        public Task<double?> GetUserTotalCashRevenueByEvent(string userId, string eventId)
        {
            throw new NotImplementedException();
        }

        public Task<double?> GetUserTotalSundayDebtByEvent(string userId, string eventId)
        {
            throw new NotImplementedException();
        }

        public async Task<List<EventReservationStatisticResult>?> GetEventReservationStatistic(string userId, string eventId)
        {
            List<EventReservationStatisticResult>? results = null;
            EventDocument? document = await _context.GetByIdAsync<EventDocument>("Events", eventId);
            List<string>? packageId = document?.EventPricingPackage;
            if (packageId != null && packageId.Any())
            {
                List<EventReservationStatisticResult> existingResults = new List<EventReservationStatisticResult>();
                foreach (var package in packageId)
                {
                    PricingDocument? existingPackage = await _context.GetByIdAsync<PricingDocument>("Users Pricing", package);
                    if (existingPackage != null)
                    {
                        existingResults.Add(new EventReservationStatisticResult()
                        {
                            PackageName = existingPackage.Name,
                            Percentage = 0,
                            Number = 0

                        });
                    }
                }

                if (existingResults != null && existingResults.Any())
                {
                    List<ReservationDocument>? reservations = await _context.GetByKeywordAsync<ReservationDocument>("Event Reservations", "EventManager", userId);
                    if (reservations != null && reservations.Any())
                    {
                        var eventReservations = (from res in reservations
                                                 where res?.ReservationEvent?.Id == eventId &&
                                                 res.Paid == true
                                                 select res).ToList();
                        if (eventReservations != null && eventReservations.Count > 0)
                        {
                            double totalReservation = eventReservations.Count;

                            var group = eventReservations.GroupBy(r => r?.ReservationPackage?.Name);
                            foreach (var item in group)
                            {
                                existingResults
                                    .Where(r => r?.PackageName?.ToLower().Trim() == item.ToList()?.FirstOrDefault()?.ReservationPackage?.Name?.ToLower().Trim())
                                    .FirstOrDefault()!.Percentage = (item.ToList().Count() / totalReservation) * 100;

                                existingResults
                                    .Where(r => r?.PackageName?.ToLower().Trim() == item.ToList()?.FirstOrDefault()?.ReservationPackage?.Name?.ToLower().Trim())
                                    .FirstOrDefault()!.Number = item.ToList().Sum(i => i.ReservationParticipants!.Count());
                            }

                            results = existingResults;
                        }


                    }
                }
            }
            return results;
        }

        public async Task<ListLinkResult> DownloadEventStatistic(string userId, string eventId)
        {
            EventDocument? document = await _context.GetByIdAsync<EventDocument>("Events", eventId);
            List<ParticipantDocument>? results = await _context.GetByKeywordAsync<ParticipantDocument>("Event Participants", "EventId", eventId);
            int present = results!.Where(p => p.Scanned == true && p.Paid == true).Count();
            int reserved = results!.Where(p => p.Paid == true).Count();
            double partPercent = present != 0 && reserved != 0 ? (present / (double)reserved) * 100 : 0;
            double totalRevenue = 0;

            List<ReservationDocument>? reservations = await _context.GetByKeywordAsync<ReservationDocument>("Event Reservations", "EventManager", userId);
            if (reservations != null && reservations.Any())
            {
                double revenu = (double)(from res in reservations
                                         where res?.ReservationEvent?.Id == eventId &&
                                         res.Paid == true
                                         select res)?.ToList()?.Sum(r => r?.TotalAmount)!;

                double com = revenu * 8 / 100;
                totalRevenue = revenu - com;
            }

            double percent =
                document?.TotalParticipants != 0 ?
                (document!.TotalParticipants / (double)document.ParticipantCount) * 100 : 0;




            List<EventStatResult>? stats = null;
            List<string>? packageId = document?.EventPricingPackage;
            if (packageId != null && packageId.Any())
            {
                stats = new List<EventStatResult>();
                foreach (var package in packageId)
                {
                    PricingDocument? existingPackage = await _context.GetByIdAsync<PricingDocument>("Users Pricing", package);
                    if (existingPackage != null)
                    {
                        stats.Add(new EventStatResult()
                        {
                            PackageName = existingPackage.Name,
                            TotalPlace = 0,
                            UnitPrice = 0,
                            TotalPrice = 0,

                        });
                    }
                }

                if (results != null && results.Any())
                {

                    if (reservations != null && reservations.Any())
                    {
                        var EventReservations = (from res in reservations
                                                 where res?.ReservationEvent?.Id == eventId &&
                                                 res.Paid == true
                                                 select res).ToList();

                        var group = EventReservations.GroupBy(r => r?.ReservationPackage?.Name);
                        foreach (var item in group)
                        {
                            int totalItem = item.ToList().Sum(i => i.ReservationParticipants!.Count);
                            double price = (double)item.ToList().FirstOrDefault()?.ReservationPackage?.Amount!;
                            double totalPrice = totalItem * price;
                            stats
                                .Where(r => r?.PackageName?.ToLower().Trim() == item.ToList()?.FirstOrDefault()?.ReservationPackage?.Name?.ToLower().Trim())
                                .FirstOrDefault()!.TotalPlace = totalItem;

                            stats
                                .Where(r => r?.PackageName?.ToLower().Trim() == item.ToList()?.FirstOrDefault()?.ReservationPackage?.Name?.ToLower().Trim())
                                .FirstOrDefault()!.UnitPrice = price;
                            stats
                                .Where(r => r?.PackageName?.ToLower().Trim() == item.ToList()?.FirstOrDefault()?.ReservationPackage?.Name?.ToLower().Trim())
                                .FirstOrDefault()!.TotalPrice = totalPrice;
                        }

                    }
                }
            }

            return new ListLinkResult()
            {
                DownloadLink = await _fileConverterServices.GenerateEventStatisticV2Pdf(document?.Title ?? "",
                DateTime.Parse(document?.EventStartDate!).ToString("dd MMM yyyy", new System.Globalization.CultureInfo("fr-FR")) + " ",
                document!.ParticipantCount, document!.TotalParticipants, document.AvaillablePlace,
                present, partPercent, totalRevenue, percent,
                document.EventCoverThumbnail ?? "", stats
                )
            };

        }

    }
}
