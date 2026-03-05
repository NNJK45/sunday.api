using Google.Cloud.Firestore;
using SUNDAY.DAL.Models.Reservation;

namespace SUNDAY.DAL.Models.Queue
{
    [FirestoreData]
    public class EventQueueDocument
    {
        [FirestoreProperty]
        public string? Id { get; set; }
        [FirestoreProperty]
        public string? ReservationCode { get; set; }
        [FirestoreProperty]
        public string? EventId { get; set; }
        [FirestoreProperty]
        public Reservation.Event? Event { get; set; }
        [FirestoreProperty]
        public string? EventEndDate { get; set; } = null;
        [FirestoreProperty]
        public string UserId { get; set; } = string.Empty;
        [FirestoreProperty]
        public string? PackageId { get; set; }
        [FirestoreProperty]
        public Package? Package { get; set; }
        [FirestoreProperty]
        public Participant? Participant { get; set; }
        public List<string>? InvitationReceivedMethod { get; set; } = new List<string>();
        [FirestoreProperty]
        public bool Accepted { get; set; } = true;
        [FirestoreProperty]
        public bool SendToDirectAccess { get; set; } = false;
        [FirestoreProperty]
        public int Position { get; set; } = 0;
        [FirestoreProperty]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        [FirestoreProperty]
        public DateTime ModifiedDate { get; set; } = DateTime.UtcNow;
        [FirestoreProperty]
        public bool Deleted { get; set; } = false;
    }
}
