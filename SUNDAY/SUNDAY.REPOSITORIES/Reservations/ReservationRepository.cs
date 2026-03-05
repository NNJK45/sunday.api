using Google.Cloud.Firestore;
using Hangfire;
using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.Event;
using SUNDAY.DAL.Models.Participants;
using SUNDAY.DAL.Models.Pricing;
using SUNDAY.DAL.Models.Reservation;
using SUNDAY.DTO.Participant.Requests;
using SUNDAY.DTO.Participant.Results;
using SUNDAY.DTO.Reservation.Requests;
using SUNDAY.DTO.Reservation.Results;
using SUNDAY.DTO.Ticket.Results;
using SUNDAY.REPOSITORIES.Invitations.Interfaces;
using SUNDAY.REPOSITORIES.Participants.Interfaces;
using SUNDAY.REPOSITORIES.Queue.Interfaces;
using SUNDAY.REPOSITORIES.Reservations.Interfaces;
using SUNDAY.TOOLS.Crypto;

namespace SUNDAY.REPOSITORIES.Reservations
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly FireStoreDBContext _context;
        private readonly IParticipantsRepository _participantsRepository;
        private readonly IEventQueueRepository _eventQueueRepository;
        private readonly IInvitationRepository _invitationRepository;

        public ReservationRepository(FireStoreDBContext context,
            IParticipantsRepository participantsRepository,
            IEventQueueRepository eventQueueRepository,
            IInvitationRepository invitationRepository)
        {
            _context = context;
            _participantsRepository = participantsRepository;
            _eventQueueRepository = eventQueueRepository;
            _invitationRepository = invitationRepository;
        }



        public async Task<bool> Create(ReservationRequest request)
        {

            PricingDocument? package = await _context.GetByIdAsync<PricingDocument>("Users Pricing", request.PricingPackage!);
            EventDocument? document = await _context.GetByIdAsync<EventDocument>("Events", request.EventId!);

            List<ParticipantRequest>? participantsEnQueue = request.Participants?.Where(p => p.InQueue == true).ToList();
            List<ParticipantRequest>? participantsDirect = request.Participants?.Where(p => p.InQueue == false).ToList();
            request.Participants = participantsDirect;

            List<ParticipantDocument>? partcipants = await _participantsRepository.Create(request,
                package?.Name!, package?.Price);

            double? totalAmount = request.Participants?.Count() * package?.Price;
            double? queueAmount = participantsEnQueue?.Count() * package?.Price;
            double? totalAmountToPaid = totalAmount - queueAmount;

            ReservationDocument doc = new ReservationDocument()
            {
                Id = Guid.NewGuid().ToString(),
                Code = request.Code,
                UserId = request.UserId,
                ReservationEvent = new()
                {
                    Id = document?.Id,
                    Title = document?.Title,
                    Category = document?.Category,
                    Thumbnail = document?.EventCoverThumbnail,
                    Address = document?.City + " - " + document?.Address + " - " + document?.Place
                },
                EventManager = document?.UserId,
                ReservationParticipants =
                partcipants?
                .Select(p => new Participant
                {
                    Id = p.Id,
                    Name = p.Name,
                    PhoneNumber = p.PhoneNumber,
                    EmailAddress = p.EmailAddress
                }).ToList(),
                ParticipantsEnQueue = participantsEnQueue?.Select(p => new Participant()
                {
                    Name = p.Name,
                    PhoneNumber = p.PhoneNumber,
                    EmailAddress = p.EmailAddress,

                }).ToList(),
                TotalParticipants = request?.Participants?.Count(),
                TotalDirectParticipants = participantsDirect?.Count() ?? 0,
                TotalParticipantEnqueue = participantsEnQueue?.Count() ?? 0,
                ReservationPackage = new Package
                {
                    Id = package?.Id,
                    Name = package?.Name,
                    Amount = package?.Price
                },
                InvitationSendMethod = request?.InvitationSendMethod,
                TotalAmount = totalAmount,
                TotalQueueAmount = queueAmount,
                Fee = 0,
                TotalAmountToPaid = totalAmountToPaid,
                Paid = package != null && package.Price != null && package.Price != 0 ? false : true,
                PaymentDate = null,
                CreatedDate = DateTime.Now.ToUniversalTime(),
                ModifiedDate = DateTime.Now.ToUniversalTime(),
                Deleted = false,
            };
            bool created = await _context.CreateAsync("Event Reservations", doc) != null;

            if (created && package?.Price == 0)
            {
                Dictionary<FieldPath, object> updatedEvent = new Dictionary<FieldPath, object>()
                {
                    {new FieldPath("TotalParticipants"),
                    (document?.TotalParticipants != null ?
                    document.TotalParticipants :0) +
                    participantsDirect!.Count },
                    {new FieldPath("AvaillablePlace"),
                    (document?.AvaillablePlace != null && document.AvaillablePlace != 0 ?
                    document.AvaillablePlace :
                    document?.TotalParticipants! != 0 ? document?.TotalParticipants! :
                    document.ParticipantCount) -
                    participantsDirect!.Count },
                    {new FieldPath("TotalParticipantsEnQueue"),
                    (document?.TotalParticipantsEnQueue != null ?
                    document.TotalParticipantsEnQueue :0) +
                    participantsEnQueue!.Count },
                    {new FieldPath("ModifiedDate"), DateTime.UtcNow.ToUniversalTime() }
                };
                await _context.UpdateFieldsAsync<EventDocument>("Events", document?.Id!, updatedEvent);

                await _eventQueueRepository.Create(
                    new DTO.Queue.Requests.EventQueueRequest()
                    {
                        Code = request?.Code,
                        UserId = request?.UserId,
                        EventId = request?.EventId,
                        Participants = participantsEnQueue,
                        InvitationSendMethod = request?.InvitationSendMethod,
                        PricingPackage = package?.Id,
                    });

                // Implement l'envoi des mail au utilisateur qui sont dans la file d'attente


                await _invitationRepository.SendUserInvitation(request?.Code!);
            }

            return created;
        }

        public async Task<ReservationRepportResult?> GetManagerBestReservations(string userId)
        {
            List<ReservationRepportItemResult>? items = new List<ReservationRepportItemResult>();
            List<ReservationDocument>? existingResevations =
                await _context.GetByKeywordAsync<ReservationDocument>("Event Reservations", "EventManager", userId);
            if (existingResevations != null && existingResevations.Count > 0)
            {
                var eventGroupedReservations = existingResevations.Where(r => r.Paid == true).GroupBy(t => t.ReservationEvent?.Id).ToList();
                foreach (var item in eventGroupedReservations)
                {
                    items.Add(new ReservationRepportItemResult()
                    {
                        EventName = item.FirstOrDefault()?.ReservationEvent?.Title!,
                        EventCategory = item.FirstOrDefault()?.ReservationEvent?.Category!,
                        EventThumbnail = item.FirstOrDefault()?.ReservationEvent?.Thumbnail!,
                        TotalEvents = item.Count()
                    });
                }
            }

            return new ReservationRepportResult()
            {
                items = items.OrderByDescending(t => t.TotalEvents).Take(4).ToList(),
                TotalEvents = existingResevations!.Where(r => r.Paid == true).Count()
            };
        }

        public async Task<List<ReservationResult>?> GetManagerReservations(string userId, int pageNumber, int numberPerPage)
        {
            List<ReservationResult>? results = new List<ReservationResult>();

            List<ReservationDocument>? existingResevations =
                await _context.GetByKeywordAsync<ReservationDocument>("Event Reservations", "EventManager", userId, pageNumber, numberPerPage)
                .ConfigureAwait(false);
            return existingResevations?.Where(r => r.Paid == true)?.Select(r =>
            {
                List<ParticipantResult>? existingPatricipants = r.ReservationParticipants?.Select(p =>
                    new ParticipantResult()
                    {
                        Name = p.Name,
                        PhoneNumber = p.PhoneNumber,
                        EmailAddress = p.EmailAddress
                    }).ToList();

                return new ReservationResult()
                {
                    Id = r.Id!,
                    EventName = r.ReservationEvent?.Title!,
                    EventThumbnail = r.ReservationEvent?.Thumbnail!,
                    Package = r.ReservationPackage?.Name,
                    Price = r.ReservationPackage?.Amount,
                    TotalPrice = r.TotalAmount!,
                    Participants = existingPatricipants ?? new(),
                    Paid = r.Paid!,
                    ReservationDate = r.CreatedDate,
                    EventEndDate = DateTime.UtcNow
                };
            }).ToList();
        }


        public async Task<List<ReservationResult>?> GetUserReservations(string userId, int pageNumber, int numberPerPage)
        {
            List<ReservationResult>? results = new List<ReservationResult>();

            List<ReservationDocument>? existingResevations =
                await _context.GetByKeywordAsync<ReservationDocument>("Event Reservations", "UserId", userId, pageNumber, numberPerPage)
                .ConfigureAwait(false);
            if (existingResevations != null && existingResevations.Count > 0)
            {
                foreach (var reservation in existingResevations)
                {
                    List<ParticipantResult>? existingPatricipants = reservation.ReservationParticipants?.Select(p =>
                    new ParticipantResult()
                    {
                        TicketLink = p.Id,
                        Name = p.Name,
                        PhoneNumber = p.PhoneNumber,
                        EmailAddress = p.EmailAddress
                    }).ToList();

                    results.Add(new ReservationResult()
                    {
                        Id = reservation.Id!,
                        EventName = reservation.ReservationEvent?.Title!,
                        EventThumbnail = reservation.ReservationEvent?.Thumbnail!,
                        Package = reservation.ReservationPackage?.Name,
                        Price = reservation.ReservationPackage?.Amount,
                        TotalPrice = reservation.TotalAmount!,
                        Participants = existingPatricipants ?? new(),
                        Paid = reservation.Paid!,
                        ReservationDate = reservation.CreatedDate,
                        EventEndDate = DateTime.UtcNow,

                    });
                }
            }
            return results;
        }

        public async Task<double?> getManagerTotalEventReserved(string userId)
        {
            List<ReservationDocument>? existingResevations =
               await _context.GetByKeywordAsync<ReservationDocument>("Event Reservations", "EventManager", userId);
            return existingResevations?.Where(r => r.Paid == true).Count();
        }

        public async Task<List<Result>?> CheckEventTicket(string userId, string code)
        {
            List<Result>? result = new();
            string decryptedCode = code.Decrypt().Split("|")[1];
            string decryptedUserName = code.Decrypt().Split("|")[0];
            if (!string.IsNullOrEmpty(decryptedCode))
            {
                ReservationDocument? reservationDocument =
                    (await _context.GetByKeywordAsync<ReservationDocument>("Event Reservations", "Code", decryptedCode))?
                    .FirstOrDefault();
                if (reservationDocument != null)
                {
                    if (reservationDocument.EventManager!.Equals(userId, StringComparison.OrdinalIgnoreCase))
                    {
                        EventDocument? eventDocument = await _context
                            .GetByIdAsync<EventDocument>("Events", reservationDocument.ReservationEvent?.Id!);

                        if (reservationDocument.ReservationParticipants != null &&
                            reservationDocument.ReservationParticipants.Count > 0)
                        {

                            List<Participant>? existingParticipants = !string.IsNullOrEmpty(decryptedUserName) ?
                                reservationDocument
                                .ReservationParticipants
                                .Where(t => t.Name!.ToLower().Trim().Equals(decryptedUserName.ToLower().Trim()))
                                .Select(p => new Participant
                                {
                                    Id = p.Id,
                                    Name = p.Name,
                                    PhoneNumber = p.PhoneNumber,
                                    EmailAddress = p.EmailAddress
                                }).ToList() : reservationDocument.ReservationParticipants
                                .Select(p => new Participant
                                {
                                    Id = p.Id,
                                    Name = p.Name,
                                    PhoneNumber = p.PhoneNumber,
                                    EmailAddress = p.EmailAddress
                                }).ToList();
                            (DateTime? scannedDate, bool? paid) = (null, null);
                            foreach (var participant in existingParticipants)
                            {
                                (scannedDate, paid) = await _participantsRepository.GetParticipantScannedDate(participant.Id!);
                                result.Add(new Result()
                                {
                                    Success = true,
                                    Message = scannedDate?
                                    .ToString("dd MMM yyyy HH:mm", new System.Globalization.CultureInfo("fr-FR")) ?? string.Empty,
                                    TicketResult = new TicketResult()
                                    {
                                        EventTitle = eventDocument?.Title?.ToUpper()!,
                                        EventThumbnail = eventDocument?.EventCoverThumbnail!,
                                        Address = eventDocument?.City + "-" + eventDocument?.Address + "-" + eventDocument?.Place,
                                        FullName = participant?.Name!,
                                        Package = reservationDocument.ReservationPackage?.Name!,
                                        StartDate = DateTime.Parse(eventDocument?.EventStartDate!).ToString("yyyy MM dd") + " " +
                                        DateTime.Parse(eventDocument?.EventStartHour!).ToString("HH:mm"),
                                        EndDate = DateTime.Parse(eventDocument?.EventEndDate!).ToString("yyyy MM dd") + " " +
                                        DateTime.Parse(eventDocument?.EventEndHour!)
                                        .ToString("HH:mm"),
                                        IsPaid = paid ?? false


                                    }
                                });

                                if (scannedDate is null)
                                {
                                    if (paid == true)
                                        BackgroundJob.Enqueue(() => _participantsRepository.SetParticipantPresenceOnEvent(participant.Id!));

                                }
                            }


                        }
                        else
                        {
                            result.Add(new Result()
                            {
                                Success = false,
                                Message = "Vous n'avez pas de réservation à cet évènement"
                            });
                        }

                    }
                    else
                    {
                        result.Add(new Result()
                        {
                            Success = false,
                            Message = "Vous n'êtes pas le manager de cet évènement"
                        });
                    }

                }
                else
                {
                    result.Add(new Result()
                    {
                        Success = false,
                        Message = "Vous n'avez pas de réservation à cet évènement"
                    });
                }
            }

            return result;

        }

        public async Task<bool> Remove(string userId, string reservationId)
        {
            bool deleted = false;

            ReservationDocument? reservationDocument = await _context.GetByIdAsync<ReservationDocument>("Event Reservations", reservationId);
            if (reservationDocument!.EventManager!.Equals(userId, StringComparison.OrdinalIgnoreCase))
            {
                deleted = _context.UpdateFieldsAsync<ReservationDocument>("Event Reservations", reservationId, new Dictionary<FieldPath, object>()
                                            {
                                                { new FieldPath("Deleted"), true }
                                            }) != null;
            }

            return deleted;
        }

        public async Task<List<ReservationResult>?> FilterReservations(string userId, string? eventTitle, string? package, DateTime? startDate, DateTime? endDate)
        {
            List<ReservationResult>? results = new List<ReservationResult>();

            List<ReservationDocument>? existingResevations =
                await _context.GetByKeywordAsync<ReservationDocument>("Event Reservations", "EventManager", userId);
            if (existingResevations != null && existingResevations.Count > 0)
            {
                if (eventTitle is not null)
                {
                    existingResevations = existingResevations
                    .Where(r => r.Paid == true && r.ReservationEvent?.Title?.ToLower().Trim() == eventTitle?.ToString()?.ToLower().Trim())
                    .ToList();
                }
                if (package is not null)
                {
                    existingResevations = existingResevations
                        .Where(r => r.Paid == true && r.ReservationPackage?.Name?.ToLower().Trim() == package?.ToString()?.ToLower().Trim())
                        .ToList();
                }
                if (startDate is not null)
                {
                    existingResevations = existingResevations
                    .Where(r => r.Paid == true && r.CreatedDate >= startDate)
                    .ToList();
                }
                if (endDate is not null)
                {
                    existingResevations = existingResevations
                    .Where(r => r.Paid == true && r.CreatedDate < endDate)
                    .ToList();
                }

                existingResevations = existingResevations
                     .OrderByDescending(t => t.CreatedDate)
                     .ToList();

                foreach (var reservation in existingResevations)
                {

                    List<ParticipantResult>? existingPatricipants = reservation.ReservationParticipants?.Select(p =>
                       new ParticipantResult()
                       {
                           Name = p.Name,
                           PhoneNumber = p.PhoneNumber,
                           EmailAddress = p.EmailAddress
                       }).ToList();

                    results.Add(new ReservationResult()
                    {
                        Id = reservation.Id!,
                        EventName = reservation.ReservationEvent?.Title!,
                        EventThumbnail = reservation.ReservationEvent?.Thumbnail!,
                        Package = reservation.ReservationPackage?.Name,
                        Price = reservation.ReservationPackage?.Amount,
                        TotalPrice = reservation.TotalAmount!,
                        Participants = existingPatricipants ?? new(),
                        Paid = reservation.Paid!,
                        ReservationDate = reservation.CreatedDate,
                        EventEndDate = DateTime.UtcNow,

                    });
                }
            }

            return results;
        }

        public async Task<double?> GetManagerReservationEventCount(string userId, string eventId)
        {
            List<ReservationDocument>? existingResevations =
               await _context.GetByKeywordAsync<ReservationDocument>("Event Reservations", "EventManager", userId);
            return (from res in existingResevations
                    where res?.ReservationEvent?.Id == eventId &&
                    res.Paid == true

                    select res).Count();
        }
    }


}
