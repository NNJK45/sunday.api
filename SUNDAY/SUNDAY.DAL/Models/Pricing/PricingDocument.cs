using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SUNDAY.DAL.Models.Pricing
{
    [FirestoreData]
    public class PricingDocument
    {
        [FirestoreProperty]
        public string? Id { get; set; }
        [FirestoreProperty]
        public string? UserId { get; set; }

        [FirestoreProperty]
        public string? Name { get; set; }
        [FirestoreProperty]
        public string? Icon { get; set; }
        [FirestoreProperty]
        public string? Color { get; set; }
        [FirestoreProperty]
        public int? Price { get; set; }
        [FirestoreProperty]
        public string? Description { get; set; }
        [FirestoreProperty]
        public DateTime CreatedDate { set; get; }

        [FirestoreProperty]
        public DateTime ModifiedDate { set; get; }

        [FirestoreProperty]
        public bool Deleted { set; get; }
    }
}
