using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUNDAY.DAL.Models.Solution
{
    [FirestoreData]
    public class SolutionDocument
    {
        [FirestoreProperty]
        public string? Name { set; get; }
        [FirestoreProperty]
        public int? Price { set; get; }
        [FirestoreProperty]
        public string? Description { set; get; }
    }
}
