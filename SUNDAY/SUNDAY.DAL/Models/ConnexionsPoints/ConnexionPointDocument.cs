using Google.Cloud.Firestore;

namespace SUNDAY.DAL.Models.ConnexionsPoints
{
    [FirestoreData]
    public class ConnexionPointDocument
    {
        [FirestoreProperty]
        public string? Id { get; set; }
        [FirestoreProperty]
        public string? UserId { get; set; }
        [FirestoreProperty]
        public string? Name { set; get; }
        [FirestoreProperty]
        public string? Address { set; get; }

        [FirestoreProperty]
        public string? Place { set; get; }

        [FirestoreProperty]
        public string? City { set; get; }
        [FirestoreProperty]
        public DateTime CreatedDate { set; get; }

        [FirestoreProperty]
        public DateTime ModifiedDate { set; get; }

        [FirestoreProperty]
        public bool Deleted { set; get; }
    }
}
