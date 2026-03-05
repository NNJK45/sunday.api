using Google.Cloud.Firestore;

namespace SUNDAY.DAL.Models.Account
{
    [FirestoreData]
    public class SundayCashAccountDocument
    {
        [FirestoreProperty]
        public string Id { get; set; } = string.Empty;
        [FirestoreProperty]
        public string UserId { set; get; } = string.Empty;
        [FirestoreProperty]
        public double Amount { set; get; } = 0;
        [FirestoreProperty]
        public double LastAmount { set; get; } = 0;
        [FirestoreProperty]
        public double TransactionAmount { set; get; } = 0;
        [FirestoreProperty]
        public string Description { set; get; } = string.Empty;
        [FirestoreProperty]
        public DateTime CreatedDate { set; get; }

        [FirestoreProperty]
        public DateTime ModifiedDate { set; get; }

        [FirestoreProperty]
        public bool Deleted { set; get; }
    }
}
