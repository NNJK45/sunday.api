using Google.Cloud.Firestore;

namespace SUNDAY.DAL.Models.Event
{
    [FirestoreData]
    public class EventDocument
    {
        [FirestoreProperty]
        public string? Id { get; set; }

        [FirestoreProperty]
        public string? UserId { get; set; }

        [FirestoreProperty]
        public string? Title { set; get; }

        [FirestoreProperty]
        public string? EventCoverThumbnail { set; get; }

        [FirestoreProperty]
        public string? EventThumbnail { set; get; }

        [FirestoreProperty]
        public string? OtherThumbnail { set; get; }

        [FirestoreProperty]
        public string? Description { set; get; }

        [FirestoreProperty]
        public string? Category { set; get; }

        [FirestoreProperty]
        public string? Address { set; get; }

        [FirestoreProperty]
        public string? Place { set; get; }

        [FirestoreProperty]
        public string? City { set; get; }

        [FirestoreProperty]
        public List<string>? EventPricingPackage { get; set; }
        [FirestoreProperty]
        public List<string>? EventSalePoint { get; set; }
        [FirestoreProperty]
        public List<string>? EventConnexionPoint { get; set; }

        [FirestoreProperty]
        public string? EventStartDate { set; get; }

        [FirestoreProperty]
        public string? EventEndDate { set; get; }

        [FirestoreProperty]
        public string? EventStartHour { set; get; }

        [FirestoreProperty]
        public string? EventEndHour { set; get; }

        [FirestoreProperty]
        public int ParticipantCount { set; get; }
        [FirestoreProperty]
        public int AvaillablePlace { set; get; }
        [FirestoreProperty]
        public int TotalParticipants { set; get; }
        [FirestoreProperty]
        public int TotalParticipantsEnQueue { set; get; }
        [FirestoreProperty]
        public bool IsPrivate { set; get; }

        [FirestoreProperty]
        public bool OnLine { set; get; }

        [FirestoreProperty]
        public string? OnLineMeetUrl { set; get; }

        [FirestoreProperty]
        public bool EventTicketCanBeSelled { set; get; }

        [FirestoreProperty]
        public bool EventQueueAccepted { set; get; }

        [FirestoreProperty]
        public bool Finished { set; get; }

        [FirestoreProperty]
        public DateTime CreatedDate { set; get; }

        [FirestoreProperty]
        public DateTime ModifiedDate { set; get; }

        [FirestoreProperty]
        public bool Deleted { set; get; }
    }
}
