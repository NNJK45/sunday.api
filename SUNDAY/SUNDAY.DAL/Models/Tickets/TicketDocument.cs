using Google.Cloud.Firestore;

namespace SUNDAY.DAL.Models.Tickets
{
    [FirestoreData]
    public class TicketDocument
    {
        [FirestoreProperty]
        public string Id { set; get; } = string.Empty;
        [FirestoreProperty]
        public string? UserId { set; get; }
        [FirestoreProperty]
        public string Name { set; get; } = string.Empty;
        [FirestoreProperty]
        public string Category { set; get; } = string.Empty;
        [FirestoreProperty]
        public string Description { set; get; } = string.Empty;
        [FirestoreProperty]
        public string TicketTemplate { set; get; } = string.Empty;
        [FirestoreProperty]
        public DateTime CreatedDate { set; get; }
        [FirestoreProperty]
        public DateTime ModifiedDate { set; get; }
        [FirestoreProperty]
        public bool Deleted { set; get; }
    }
}
