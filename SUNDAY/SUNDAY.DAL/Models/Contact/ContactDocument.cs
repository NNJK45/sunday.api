using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUNDAY.DAL.Models.Contact
{
    [FirestoreData]
    public class ContactDocument
    {
        [FirestoreProperty]
        public string Id { set; get; } = string.Empty;
        [FirestoreProperty]
        public string UserId { set; get; } = string.Empty;
        [FirestoreProperty]
        public string PhoneNumber { set; get; } = string.Empty;
        [FirestoreProperty]
        public string EmailAddress { set; get; } = string.Empty;
        [FirestoreProperty]
        public string WhatsAppPhoneNumber { set; get; } = string.Empty;
        [FirestoreProperty]
        public bool UseToContactMe { set; get; } = false;
        [FirestoreProperty]
        public DateTime CreatedDate { set; get; }
        [FirestoreProperty]
        public DateTime ModifiedDate { set; get; }
        [FirestoreProperty]
        public bool Deleted { set; get; }
    }
}
