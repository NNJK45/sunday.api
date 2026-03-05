using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUNDAY.DAL.Models.Payment
{
    [FirestoreData]
    public class PaymentDocument
    {
        [FirestoreProperty]
        public string Id { get; set; } = string.Empty;
        [FirestoreProperty]
        public string UserName { set; get; } = string.Empty;
        [FirestoreProperty]
        public string PhoneNumber { set;get; } = string.Empty;
        [FirestoreProperty]
        public string Email { set; get; } = string.Empty; 
        [FirestoreProperty]
        public string OrderId { get; set; } = string.Empty;
        [FirestoreProperty]
        public string PaymentMethod { set; get; } = string.Empty;
        [FirestoreProperty]
        public string CreditCardNumber { set; get; } = string.Empty;
        [FirestoreProperty]
        public string PaiementPhoneNumber { set; get; } = string.Empty;
        [FirestoreProperty]
        public string Application { get; set; } = string.Empty;
        [FirestoreProperty]
        public string AppTransactionReference { get; set; } = string.Empty;
        [FirestoreProperty]
        public string OperatorTransactionReference { get; set; } = string.Empty;
        [FirestoreProperty]
        public string TransactionReference { get; set; } = string.Empty;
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
        public string CustomerPhoneNumber { get; set; } = string.Empty;
        [FirestoreProperty]
        public string Signature { get; set; } = string.Empty;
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
