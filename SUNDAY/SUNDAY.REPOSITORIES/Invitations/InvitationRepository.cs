using FirebaseAdmin.Auth;
using Google.Cloud.Firestore;
using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.Contact;
using SUNDAY.DAL.Models.Event;
using SUNDAY.DAL.Models.Participants;
using SUNDAY.DAL.Models.Pricing;
using SUNDAY.DAL.Models.Reservation;
using SUNDAY.REPOSITORIES.Invitations.Interfaces;
using SUNDAY.TOOLS.FileConverter.Interfaces;
using SUNDAY.TOOLS.MailsSender.MailsSender.interfaces;

namespace SUNDAY.REPOSITORIES.Invitations
{
    public class InvitationRepository : IInvitationRepository
    {
        private readonly FireStoreDBContext _context;
        private readonly IMailsSenderService _mailsSenderService;
        private readonly IFileConverterServices _fileConverterServices;
        public InvitationRepository(FireStoreDBContext context,
            IMailsSenderService mailsSenderService,
            IFileConverterServices fileConverterServices)
        {
            _context = context;
            _mailsSenderService = mailsSenderService;
            _fileConverterServices = fileConverterServices;
        }

        public async Task SendUserInvitation(string code)
        {
            ReservationDocument? reservationDocument = _context.GetByKeywordAsync<ReservationDocument>("Event Reservations",
                "Code", code).Result!.FirstOrDefault();

            if (reservationDocument != null)
            {
                PricingDocument? package = await _context.GetByIdAsync<PricingDocument>("Users Pricing", reservationDocument.ReservationPackage?.Id!);
                EventDocument? eventDocument = await _context.GetByIdAsync<EventDocument>("Events", reservationDocument.ReservationEvent?.Id!);
                string name = string.Empty;
                string email = string.Empty;
                string phone = string.Empty;
                string contact = string.Empty;
                UserRecord user = await FirebaseAuth.DefaultInstance.GetUserAsync(eventDocument?.UserId!);
                name = user.DisplayName;
                List<ContactDocument>? existingContacts = await _context.GetByKeywordAsync<ContactDocument>("Contacts", "UserId", eventDocument?.UserId!);
                if (existingContacts != null && existingContacts.Count > 0)
                {
                    email = existingContacts.FirstOrDefault()!.EmailAddress;
                    phone = existingContacts.FirstOrDefault()!.PhoneNumber;
                }
                List<ParticipantDocument> particpants = new List<ParticipantDocument>();
                foreach (var participant in reservationDocument.ReservationParticipants!)
                {

                    contact = participant.PhoneNumber != null && participant.PhoneNumber.Length > 0 ? participant.PhoneNumber! : participant.EmailAddress!;
                    string currentParticpantTicket = await _fileConverterServices
                        .PDFITextGeneratorV2Async(false,
                        code, participant.Name!, name, email, phone,
                        eventDocument?.Title?.ToUpper()!,
                        DateTime.Parse(eventDocument?.EventStartDate!).Date + DateTime.Parse(eventDocument?.EventStartHour!).TimeOfDay,
                        DateTime.Parse(eventDocument?.EventEndDate!).Date + DateTime.Parse(eventDocument?.EventEndHour!).TimeOfDay,
                        eventDocument?.City + " - " + eventDocument?.Address, eventDocument?.Place,
                        !string.IsNullOrEmpty(eventDocument?.OnLineMeetUrl) ? eventDocument.OnLineMeetUrl : "",
                        package?.Name ?? "",
                        reservationDocument.ReservationPackage?.Amount + "",
                        eventDocument?.EventCoverThumbnail!, contact);
                    //string currentParticpantTicket = await _fileConverterServices
                    //    .PDFITextGeneratorAsync(
                    //    code, participant.Name!, name, email, phone,
                    //    eventDocument?.Title?.ToUpper()!,
                    //    DateTime.Parse(eventDocument?.EventStartDate!).ToString("dd MMM yyy"), DateTime.Parse(eventDocument?.EventStartHour!).ToString("hh:mm"),
                    //    DateTime.Parse(eventDocument?.EventEndDate!).ToString("dd MMM yyy"), DateTime.Parse(eventDocument?.EventEndHour!).ToString("hh:mm"),
                    //    eventDocument?.City + " - " + eventDocument?.Address + " - " + eventDocument?.Place,
                    //    !string.IsNullOrEmpty(eventDocument?.OnLineMeetUrl) ? eventDocument.OnLineMeetUrl : "",
                    //    package?.Name ?? "",
                    //    reservationDocument.ReservationPackage?.Amount + "",
                    //    eventDocument?.EventCoverThumbnail!, contact);

                    ParticipantDocument? existingParticipant = await _context.GetByIdAsync<ParticipantDocument>("Event Participants", participant.Id!);
                    existingParticipant!.InvitationThumbnailLink = currentParticpantTicket;
                    particpants.Add(existingParticipant);

                    bool updated = await _context.UpdateFieldsAsync<ParticipantDocument>(
                        "Event Participants",
                        participant?.Id ?? "",
                            new Dictionary<FieldPath, object>(){
                             { new FieldPath("InvitationThumbnailLink"), currentParticpantTicket }
                            }
                        ) != null;

                }
                await SendParticipantEmailInvitation(
                    particpants, eventDocument ?? new(), name, email, phone,
                    code, reservationDocument, contact);

                return;
            }
        }


        public async Task SendUserInvitation(string code, string participantNname)
        {
            ReservationDocument? reservationDocument = _context.GetByKeywordAsync<ReservationDocument>("Event Reservations", "Code", code).Result!.FirstOrDefault();

            if (reservationDocument != null)
            {
                PricingDocument? package = await _context.GetByIdAsync<PricingDocument>("Users Pricing", reservationDocument.ReservationPackage?.Id!);
                EventDocument? eventDocument = await _context.GetByIdAsync<EventDocument>("Events", reservationDocument.ReservationEvent?.Id!);
                string name = string.Empty;
                string email = string.Empty;
                string phone = string.Empty;
                string contact = string.Empty;
                UserRecord user = await FirebaseAuth.DefaultInstance.GetUserAsync(eventDocument?.UserId!);
                name = user.DisplayName;
                List<ContactDocument>? existingContacts = await _context.GetByKeywordAsync<ContactDocument>("Contacts", "UserId", eventDocument?.UserId!);
                if (existingContacts != null && existingContacts.Count > 0)
                {
                    email = existingContacts.FirstOrDefault()!.EmailAddress;
                    phone = existingContacts.FirstOrDefault()!.PhoneNumber;
                }
                List<ParticipantDocument> particpants = new List<ParticipantDocument>();
                var participant = reservationDocument.ReservationParticipants?
                    .Where(p => p.Name?.ToLower().Trim() == participantNname.ToLower().Trim()).FirstOrDefault();
                contact = participant?.PhoneNumber != null && participant.PhoneNumber.Length > 0 ? participant.PhoneNumber! : participant.EmailAddress!;
                string currentParticpantTicket = await _fileConverterServices
                    .PDFITextGeneratorV2Async(false, code, participant.Name!, name, email, phone,
                    eventDocument?.Title?.ToUpper()!,
                    DateTime.Parse(eventDocument?.EventStartDate!).Date + DateTime.Parse(eventDocument?.EventStartHour!).TimeOfDay,
                    DateTime.Parse(eventDocument?.EventEndDate!).Date + DateTime.Parse(eventDocument?.EventEndHour!).TimeOfDay,
                    eventDocument?.City + " - " + eventDocument?.Address, eventDocument?.Place, !string.IsNullOrEmpty(eventDocument?.OnLineMeetUrl) ? eventDocument.OnLineMeetUrl : "",
                    package?.Name ?? "", reservationDocument.ReservationPackage?.Amount + "", eventDocument?.EventCoverThumbnail!, contact);

                //string currentParticpantTicket = await _fileConverterServices
                //       .PDFITextGeneratorAsync(
                //       code, participant.Name!, name, email, phone,
                //       eventDocument?.Title?.ToUpper()!,
                //       DateTime.Parse(eventDocument?.EventStartDate!).ToString("dd MMM yyy"), DateTime.Parse(eventDocument?.EventStartHour!).ToString("hh:mm"),
                //       DateTime.Parse(eventDocument?.EventEndDate!).ToString("dd MMM yyy"), DateTime.Parse(eventDocument?.EventEndHour!).ToString("hh:mm"),
                //       eventDocument?.City + " - " + eventDocument?.Address + " - " + eventDocument?.Place,
                //       !string.IsNullOrEmpty(eventDocument?.OnLineMeetUrl) ? eventDocument.OnLineMeetUrl : "",
                //       package?.Name ?? "",
                //       reservationDocument.ReservationPackage?.Amount + "",
                //       eventDocument?.EventCoverThumbnail!, contact);
                ParticipantDocument? existingParticipant = await _context.GetByIdAsync<ParticipantDocument>("Event Participants", participant.Id!);
                existingParticipant!.InvitationThumbnailLink = currentParticpantTicket;
                particpants.Add(existingParticipant);

                bool updated = await _context.UpdateFieldsAsync<ParticipantDocument>(
                    "Event Participants",
                    participant?.Id ?? "",
                        new Dictionary<FieldPath, object>(){
                             { new FieldPath("InvitationThumbnailLink"), currentParticpantTicket }
                        }
                    ) != null;
                await SendParticipantEmailInvitation(
                    particpants, eventDocument ?? new(), name, email, phone,
                    code, reservationDocument, contact);

                return;
            }
        }


        private async Task SendParticipantEmailInvitation(
            List<ParticipantDocument> participants, EventDocument eventDocument, string name,
            string email, string phone, string code, ReservationDocument reservationDocument, string contact)
        {
            foreach (var participant in participants)
            {
                bool sended = await _mailsSenderService.SendInvitationEventEmailTemplate(
           "french", code, participant.Name!, name, email, phone,
                      eventDocument.Title!.ToUpper(),
                      DateTime.Parse(eventDocument.EventStartDate!).ToString("dd MMM yyyy", new System.Globalization.CultureInfo("fr-FR")),
                      DateTime.Parse(eventDocument.EventStartHour!).ToString("HH:mm", new System.Globalization.CultureInfo("fr-FR")),
                      DateTime.Parse(eventDocument.EventEndDate!).ToString("dd MMM yyyy", new System.Globalization.CultureInfo("fr-FR")),
                      DateTime.Parse(eventDocument.EventEndHour!).ToString("HH:mm", new System.Globalization.CultureInfo("fr-FR")),
                      eventDocument.City + "-" + eventDocument.Address + "-" + eventDocument.Place,
                      !string.IsNullOrEmpty(eventDocument.OnLineMeetUrl) ? eventDocument.OnLineMeetUrl : "",
                      reservationDocument.ReservationPackage?.Amount + "", eventDocument.EventCoverThumbnail!,
                      contact, participant.EmailAddress ?? "", participant.InvitationThumbnailLink!
                      );
            }

        }

        public async Task SendUserReservationCode(string code)
        {
            ReservationDocument? reservationDocument = _context.GetByKeywordAsync<ReservationDocument>("Event Reservations", "Code", code).Result!.FirstOrDefault();

            if (reservationDocument != null)
            {
                PricingDocument? package = await _context.GetByIdAsync<PricingDocument>("Users Pricing", reservationDocument.ReservationPackage?.Id!);
                EventDocument? eventDocument = await _context.GetByIdAsync<EventDocument>("Events", reservationDocument.ReservationEvent?.Id!);
                string name = string.Empty;
                string email = string.Empty;
                string phone = string.Empty;
                string contact = string.Empty;
                UserRecord user = await FirebaseAuth.DefaultInstance.GetUserAsync(eventDocument?.UserId!);
                name = user.DisplayName;
                List<ContactDocument>? existingContacts = await _context.GetByKeywordAsync<ContactDocument>("Contacts", "UserId", eventDocument?.UserId!);
                if (existingContacts != null && existingContacts.Count > 0)
                {
                    email = existingContacts.FirstOrDefault()!.EmailAddress;
                    phone = existingContacts.FirstOrDefault()!.PhoneNumber;
                }
                List<ParticipantDocument> particpants = new List<ParticipantDocument>();
                foreach (var participant in reservationDocument.ReservationParticipants!)
                {

                    contact = participant.PhoneNumber != null && participant.PhoneNumber.Length > 0 ? participant.PhoneNumber! : participant.EmailAddress!;

                    string currentParticpantTicket = await _fileConverterServices
                        .PDFITextGeneratorV2Async(true, code, participant.Name!, name, email, phone,
                        eventDocument?.Title?.ToUpper()!,
                        DateTime.Parse(eventDocument?.EventStartDate!).Date + DateTime.Parse(eventDocument?.EventStartHour!).TimeOfDay,
                        DateTime.Parse(eventDocument?.EventEndDate!).Date + DateTime.Parse(eventDocument?.EventEndHour!).TimeOfDay,
                        eventDocument?.City + " - " + eventDocument?.Address, eventDocument?.Place, !string.IsNullOrEmpty(eventDocument?.OnLineMeetUrl) ? eventDocument.OnLineMeetUrl : "",
                        package?.Name ?? "", reservationDocument.ReservationPackage?.Amount + "", eventDocument?.EventCoverThumbnail!, contact);

                    //string currentParticpantTicket = await _fileConverterServices
                    //   .PDFITextGeneratorAsync(
                    //   code, participant.Name!, name, email, phone,
                    //   eventDocument?.Title?.ToUpper()!,
                    //   DateTime.Parse(eventDocument?.EventStartDate!).ToString("dd MMM yyy"), DateTime.Parse(eventDocument?.EventStartHour!).ToString("hh:mm"),
                    //   DateTime.Parse(eventDocument?.EventEndDate!).ToString("dd MMM yyy"), DateTime.Parse(eventDocument?.EventEndHour!).ToString("hh:mm"),
                    //   eventDocument?.City + " - " + eventDocument?.Address + " - " + eventDocument?.Place,
                    //   !string.IsNullOrEmpty(eventDocument?.OnLineMeetUrl) ? eventDocument.OnLineMeetUrl : "",
                    //   package?.Name ?? "",
                    //   reservationDocument.ReservationPackage?.Amount + "",
                    //   eventDocument?.EventCoverThumbnail!, contact);
                    ParticipantDocument? existingParticipant = await _context.GetByIdAsync<ParticipantDocument>("Event Participants", participant.Id!);
                    existingParticipant!.InvitationThumbnailLink = currentParticpantTicket;
                    particpants.Add(existingParticipant);

                    bool updated = await _context.UpdateFieldsAsync<ParticipantDocument>(
                        "Event Participants",
                        participant?.Id ?? "",
                            new Dictionary<FieldPath, object>(){
                             { new FieldPath("InvitationThumbnailLink"), currentParticpantTicket }
                            }
                        ) != null;

                }
                await SendParticipantReservationCodeEmail(
                    particpants, eventDocument ?? new(), name, email, phone,
                    code, reservationDocument, contact);

                return;
            }
        }

        private async Task SendParticipantReservationCodeEmail(
            List<ParticipantDocument> participants, EventDocument eventDocument, string name,
            string email, string phone, string code, ReservationDocument reservationDocument, string contact)
        {
            foreach (var participant in participants)
            {
                bool sended = await _mailsSenderService.SendReservationCodeEventEmailTemplate(
           "french", code, participant.Name!, eventDocument.Title!.ToUpper(),
                      DateTime.Parse(eventDocument.EventStartDate!).ToString("dd MMM yyyy", new System.Globalization.CultureInfo("fr-FR")),
                      DateTime.Parse(eventDocument.EventStartHour!).ToString("HH:mm", new System.Globalization.CultureInfo("fr-FR")),
                      DateTime.Parse(eventDocument.EventEndDate!).ToString("dd MMM yyyy", new System.Globalization.CultureInfo("fr-FR")),
                      DateTime.Parse(eventDocument.EventEndHour!).ToString("HH:mm", new System.Globalization.CultureInfo("fr-FR")),
                      eventDocument.City + "-" + eventDocument.Address + "-" + eventDocument.Place,
                      reservationDocument.ReservationPackage?.Amount + "", eventDocument.EventCoverThumbnail!,
                      contact, participant.EmailAddress ?? "", participant.InvitationThumbnailLink!
                      );
            }

        }
    }
}


