using Google.Cloud.Firestore;

namespace SUNDAY.DAL.Models.Reservation
{
    [FirestoreData]
    public class ReservationDocument
    {
        [FirestoreProperty]
        public string? Id { get; set; }
        [FirestoreProperty]
        public string? Code { get; set; }
        [FirestoreProperty]
        public string? UserId { get; set; }
        [FirestoreProperty]
        public Event? ReservationEvent { get; set; }
        [FirestoreProperty]
        public string? EventManager { get; set; }
        [FirestoreProperty]
        public List<Participant>? ReservationParticipants { get; set; }
        [FirestoreProperty]
        public List<Participant>? ParticipantsEnQueue { set; get; }
        [FirestoreProperty]
        public int? TotalParticipants { get; set; }
        [FirestoreProperty]
        public int TotalDirectParticipants { set; get; } = 0;
        [FirestoreProperty]
        public int TotalParticipantEnqueue { set; get; } = 0;
        [FirestoreProperty]
        public Package? ReservationPackage { get; set; }
        [FirestoreProperty]
        public List<string>? InvitationSendMethod { get; set; }
        [FirestoreProperty]
        public double? TotalAmount { set; get; }
        [FirestoreProperty]
        public double? Fee { set; get; }
        [FirestoreProperty]
        public double? TotalAmountToPaid { set; get; }
        [FirestoreProperty]
        public double? TotalQueueAmount { set; get; }
        [FirestoreProperty]
        public bool? Paid { get; set; }
        [FirestoreProperty]
        public DateTime? PaymentDate { set; get; }
        [FirestoreProperty]
        public DateTime CreatedDate { set; get; }
        [FirestoreProperty]
        public DateTime ModifiedDate { set; get; }
        [FirestoreProperty]
        public bool Deleted { set; get; }
        [FirestoreProperty]
        public bool? DeletedByUser { set; get; }


    }

    [FirestoreData]
    public class Participant
    {
        [FirestoreProperty]
        public string? Id { get; set; }
        [FirestoreProperty]
        public string? Name { get; set; }
        [FirestoreProperty]
        public string? PhoneNumber { get; set; }
        [FirestoreProperty]
        public string? EmailAddress { get; set; }
    };


    [FirestoreData]
    public class Event
    {

        [FirestoreProperty]
        public string? Id { get; set; }
        [FirestoreProperty]
        public string? Title { get; set; }
        [FirestoreProperty]
        public string? Category { get; set; }
        [FirestoreProperty]
        public string? Thumbnail { get; set; }
        [FirestoreProperty]
        public string? Address { get; set; }

    }


    [FirestoreData]
    public class Package
    {
        [FirestoreProperty]
        public string? Id { get; set; }
        [FirestoreProperty]
        public string? Name { get; set; }
        [FirestoreProperty]
        public int? Amount { get; set; }
    };
}
