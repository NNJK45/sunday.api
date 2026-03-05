using Google.Cloud.Firestore;

namespace SUNDAY.DAL.Models.SubAccount
{
    [FirestoreData]
    public class SubAccountDocument
    {
        [FirestoreProperty]
        public string Id { get; set; } = string.Empty;
        [FirestoreProperty]
        public string AccountId { set; get; } = string.Empty;
        [FirestoreProperty]
        public string SubAccountId { set; get; } = string.Empty;
        [FirestoreProperty]
        public string FullName { set; get; } = string.Empty;
        [FirestoreProperty]
        public string EmailAddress { set; get; } = string.Empty;
        [FirestoreProperty]
        public string PhoneNumber { set; get; } = string.Empty;
        [FirestoreProperty]
        public string Role { set; get; } = string.Empty;
        [FirestoreProperty]
        public DateTime CreatedDate { set; get; }
        [FirestoreProperty]
        public DateTime ModifiedDate { set; get; }
        [FirestoreProperty]
        public bool Deleted { set; get; }
    }
}
