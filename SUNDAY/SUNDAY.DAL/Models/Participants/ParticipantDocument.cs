using Google.Cloud.Firestore;

namespace SUNDAY.DAL.Models.Participants
{
    [FirestoreData]
    public class ParticipantDocument
    {
        [FirestoreProperty]
        public string? Id { get; set; }
        [FirestoreProperty]
        public string? UserId { get; set; }
        [FirestoreProperty]
        public string? EventId { get; set; }
        [FirestoreProperty]
        public string? Name { get; set; }
        [FirestoreProperty]
        public string? EmailAddress { get; set; }
        [FirestoreProperty]
        public string? PhoneNumber { get; set; }
        [FirestoreProperty]
        public string? PricingPackage { get; set; }
        [FirestoreProperty]
        public string? PackageName { get; set; }
        [FirestoreProperty]
        public int? PackagePrice { get; set; }
        [FirestoreProperty]
        public bool? Paid { get; set; } = false;
        [FirestoreProperty]
        public bool Scanned { get; set; } = false;
        [FirestoreProperty]
        public List<string>? InvitationSendMethod { get; set; }
        [FirestoreProperty]
        public string? InvitationThumbnailLink { set; get; }
        [FirestoreProperty]
        public DateTime CreatedDate { set; get; }
        [FirestoreProperty]
        public DateTime? ScannedDate { set; get; } = null;

        [FirestoreProperty]
        public DateTime ModifiedDate { set; get; }

        [FirestoreProperty]
        public bool Deleted { set; get; }
    }
}
