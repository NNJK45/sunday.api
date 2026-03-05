using Google.Cloud.Firestore;

namespace SUNDAY.DAL.Models.Manager
{
    [FirestoreData]
    public class ManagerDocument
    {
        [FirestoreProperty]
        public string Id { get; set; } = string.Empty;
        [FirestoreProperty]
        public string FullName { set; get; } = string.Empty;
        [FirestoreProperty]
        public string AccountType { get; set; } = string.Empty;
        [FirestoreProperty]
        public string CompagnyName { set; get; } = string.Empty;
        [FirestoreProperty]
        public string CompagnyType { set; get; } = string.Empty;
        [FirestoreProperty]
        public DateTime CreatedDate { set; get; }
        [FirestoreProperty]
        public DateTime ModifiedDate { set; get; }
        [FirestoreProperty]
        public bool Deleted { set; get; }
    }
}
