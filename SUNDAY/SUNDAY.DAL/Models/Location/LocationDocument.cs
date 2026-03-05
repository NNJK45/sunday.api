using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUNDAY.DAL.Models.Location
{
    [FirestoreData]
    public class LocationDocument
    {
        [FirestoreProperty]
        public string Id { set;get; } = string.Empty;
        [FirestoreProperty]
        public string UserId { set; get; } = string.Empty;
        [FirestoreProperty]
        public string Country { set; get; } = string.Empty;
        [FirestoreProperty]
        public string City { set; get; } = string.Empty;
        [FirestoreProperty]
        public string Address { set; get; } = string.Empty;
        [FirestoreProperty]
        public string PostalCode { set; get; } = string.Empty;
        [FirestoreProperty]
        public DateTime CreatedDate { set; get; }
        [FirestoreProperty]
        public DateTime ModifiedDate { set; get; }
        [FirestoreProperty]
        public bool Deleted { set; get; }
    }
}
