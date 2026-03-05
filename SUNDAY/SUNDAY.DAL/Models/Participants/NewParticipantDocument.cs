using Google.Cloud.Firestore;

namespace SUNDAY.DAL.Models.Participants
{
    [FirestoreData]
    public class NewParticipantDocument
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
        public List<string>? InvitationSendMethod { get; set; }
        [FirestoreProperty]
        public string? InvitationThumbnailLink { set; get; }
        [FirestoreProperty]
        public DateTime CreatedDate { set; get; }

        [FirestoreProperty]
        public DateTime ModifiedDate { set; get; }

        [FirestoreProperty]
        public bool Deleted { set; get; }
    }
}
