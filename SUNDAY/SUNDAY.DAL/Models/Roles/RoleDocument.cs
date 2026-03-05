using Google.Cloud.Firestore;

namespace SUNDAY.DAL.Models.Roles
{
    [FirestoreData]
    public class RoleDocument
    {
        [FirestoreProperty]
        public string? Id { get; set; }
        [FirestoreProperty]
        public string? UserId { get; set; }

        [FirestoreProperty]
        public string? Role { get; set; }
        [FirestoreProperty]
        public string? Code { get; set; }
        [FirestoreProperty]
        public DateTime CreatedDate { set; get; }

        [FirestoreProperty]
        public DateTime ModifiedDate { set; get; }

        [FirestoreProperty]
        public bool Deleted { set; get; }
    }
}
