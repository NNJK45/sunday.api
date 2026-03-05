using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUNDAY.DAL.Models.Transaction
{
    [FirestoreData]
    public class TransactionDocument
    {
        [FirestoreProperty]
        public string Id { get; set; } = string.Empty;
        [FirestoreProperty]
        public string UserId { set; get; } = string.Empty;
        [FirestoreProperty]
        public string Name { set; get; } = string.Empty;
        [FirestoreProperty]
        public double Amount { set; get; } = 0;
        [FirestoreProperty]
        public string Action { set; get; } = string.Empty;
        [FirestoreProperty]
        public string Description { set;get; } = string.Empty;
        [FirestoreProperty]
        public DateTime CreatedDate { set; get; }

        [FirestoreProperty]
        public DateTime ModifiedDate { set; get; }

        [FirestoreProperty]
        public bool Deleted { set; get; }

    }
}
