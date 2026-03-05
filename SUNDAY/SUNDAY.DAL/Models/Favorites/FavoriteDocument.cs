using Google.Cloud.Firestore;

namespace SUNDAY.DAL.Models.Favorites;

[FirestoreData]
public class FavoriteDocument
{
    [FirestoreProperty]
    public string Id { get; set; } = string.Empty;
    [FirestoreProperty]
    public string UserId { set; get; } = string.Empty;
    [FirestoreProperty]
    public string EventId { set; get; } = string.Empty;
    [FirestoreProperty]
    public string Thumbnail { set; get; } = string.Empty;
    [FirestoreProperty]
    public string Title { set; get; } = string.Empty;
    [FirestoreProperty]
    public string Location { set; get; } = string.Empty;
    [FirestoreProperty]
    public string EventDate { set; get; } = string.Empty;
    [FirestoreProperty]
    public bool Active { set; get; }
    [FirestoreProperty]
    public DateTime CreatedDate { set; get; }
    [FirestoreProperty]
    public DateTime ModifiedDate { set; get; }
    [FirestoreProperty]
    public bool Deleted { set; get; }
}
