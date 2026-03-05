using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUNDAY.DAL.Models.Commission
{
    [FirestoreData]
    public class CommissionDocument
    {
        [FirestoreProperty]
        public string Id { set; get; } = string.Empty;
        [FirestoreProperty]
        public double Min { set; get; } = 0;
        [FirestoreProperty]
        public double Max { set; get; } = 0;
        [FirestoreProperty]
        public double Percentage { set; get; } = 0;
        [FirestoreProperty]
        public DateTime CreatedDate { set;get; } = DateTime.Now;
        [FirestoreProperty]
        public DateTime ModifiedDate { set; get; } = DateTime.Now;
        [FirestoreProperty]
        public bool Deleted { set; get; } = false;
    }
}
