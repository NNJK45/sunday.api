using Google.Cloud.Firestore;

namespace SUNDAY.DAL.Models.Category
{
    [FirestoreData]
    public class CategoryDocument
    {
        [FirestoreProperty]
        public string? Id { get; set; }
        [FirestoreProperty]
        public string? Name { get; set; }
        [FirestoreProperty]
        public string? Thumbnail { get; set; }
        [FirestoreProperty]
        public DateTime CreatedDate { set; get; }
        [FirestoreProperty]
        public DateTime ModifiedDate { set; get; }
        [FirestoreProperty]
        public bool Deleted { set; get; }
    }
}
