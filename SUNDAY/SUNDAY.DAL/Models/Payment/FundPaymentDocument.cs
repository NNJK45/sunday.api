using Google.Cloud.Firestore;

namespace SUNDAY.DAL.Models.Payment
{
    [FirestoreData]
    public class FundPaymentDocument
    {
        [FirestoreProperty]
        public string Id { get; set; } = string.Empty;
        [FirestoreProperty]
        public string UserName { set; get; } = string.Empty;
        [FirestoreProperty]
        public string PhoneNumber { set; get; } = string.Empty;
        [FirestoreProperty]
        public string Email { set; get; } = string.Empty;
        [FirestoreProperty]
        public string OrderId { get; set; } = string.Empty;
        [FirestoreProperty]
        public string UserId { get; set; } = string.Empty;
        [FirestoreProperty]
        public string EventId { get; set; } = string.Empty;
        [FirestoreProperty]
        public string PaymentMethod { set; get; } = string.Empty;
        [FirestoreProperty]
        public string PaiementPhoneNumber { set; get; } = string.Empty;
        [FirestoreProperty]
        public string TransactionType { get; set; } = string.Empty;
        [FirestoreProperty]
        public int TransactionAmount { get; set; } = 0;
        [FirestoreProperty]
        public int TransactionFees { get; set; } = 0;
        [FirestoreProperty]
        public string TransactionCurrency { get; set; } = string.Empty;
        [FirestoreProperty]
        public string TransactionOperator { get; set; } = string.Empty;
        [FirestoreProperty]
        public string TransactionStatus { get; set; } = string.Empty;
        [FirestoreProperty]
        public string TransactionReason { get; set; } = string.Empty;
        [FirestoreProperty]
        public string TransactionMessage { get; set; } = string.Empty;
        [FirestoreProperty]
        public bool Paid { set; get; } = false;
        [FirestoreProperty]
        public string Amount { get; set; } = string.Empty;
        [FirestoreProperty]
        public DateTime PaymentDate { set; get; }
        [FirestoreProperty]
        public DateTime CreatedDate { set; get; }

        [FirestoreProperty]
        public DateTime ModifiedDate { set; get; }

        [FirestoreProperty]
        public bool Deleted { set; get; }
    }
}
