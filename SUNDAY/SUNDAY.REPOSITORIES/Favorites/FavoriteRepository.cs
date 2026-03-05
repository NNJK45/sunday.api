using Google.Cloud.Firestore;
using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.Event;
using SUNDAY.DAL.Models.Favorites;
using SUNDAY.DTO.Favorites.Results;
using SUNDAY.REPOSITORIES.Favorites.Interfaces;

namespace SUNDAY.REPOSITORIES.Favorites;

public class FavoriteRepository : IFavoriteRepository
{
    private readonly FireStoreDBContext _context;
    public FavoriteRepository(FireStoreDBContext context)
    {
        _context = context;
    }

    public async Task AddToFavorites(string userId, string eventId)
    {
        List<FavoriteDocument>? results = await _context.GetByKeywordAsync<FavoriteDocument>("Favorites", "UserId", userId);
        if (results == null)
        {
            EventDocument? eventDoc = await _context.GetByIdAsync<EventDocument>("Events", eventId);
            FavoriteDocument document = new FavoriteDocument()
            {
                Id = Guid.NewGuid().ToString(),
                UserId = userId,
                EventId = eventId,
                Thumbnail = eventDoc?.EventCoverThumbnail!,
                Title = eventDoc?.Title!,
                Location = eventDoc?.City + ", " + eventDoc?.Address + "-" + eventDoc?.Place,
                EventDate = DateTime.Parse(eventDoc?.EventStartDate!).ToString("dd MMM yyyy", new System.Globalization.CultureInfo("fr-FR")) + " " +
                                    DateTime.Parse(eventDoc?.EventStartHour!).ToString("HH:mm", new System.Globalization.CultureInfo("fr-FR")),
                Active = true,
                CreatedDate = DateTime.Now.ToUniversalTime(),
                ModifiedDate = DateTime.Now.ToUniversalTime(),
                Deleted = false,
            };
            await _context.CreateAsync("Favorites", document);
        }
        else
        {
            var result = (from res in results
                          where res.EventId == eventId
                          select res).FirstOrDefault();
            if (result != null && result?.Active == false)
            {
                await _context.UpdateFieldsAsync<FavoriteDocument>("Favorites", result.Id, new Dictionary<FieldPath, object>()
                                            {
                                                { new FieldPath("Active"), true }
                                            });
            }
            else if (result == null)
            {
                EventDocument? eventDoc = await _context.GetByIdAsync<EventDocument>("Events", eventId);
                FavoriteDocument document = new FavoriteDocument()
                {
                    Id = Guid.NewGuid().ToString(),
                    UserId = userId,
                    EventId = eventId,
                    Thumbnail = eventDoc?.EventCoverThumbnail!,
                    Title = eventDoc?.Title!,
                    Location = eventDoc?.City + ", " + eventDoc?.Address + "-" + eventDoc?.Place,
                    EventDate = DateTime.Parse(eventDoc?.EventStartDate!).ToString("dd MMM yyyy", new System.Globalization.CultureInfo("fr-FR")) + " " +
                                        DateTime.Parse(eventDoc?.EventStartHour!).ToString("HH:mm", new System.Globalization.CultureInfo("fr-FR")),
                    Active = true,
                    CreatedDate = DateTime.Now.ToUniversalTime(),
                    ModifiedDate = DateTime.Now.ToUniversalTime(),
                    Deleted = false,
                };
                bool created = await _context.CreateAsync("Favorites", document) != null;

            }
        }
    }


    public async Task RemoveEventToFavorites(string userId, string eventId)
    {
        FavoriteDocument? result = (from fv in await _context.GetByKeywordAsync<FavoriteDocument>("Favorites", "UserId", userId)
                                    where fv.EventId == eventId && fv.Active == true
                                    select fv).FirstOrDefault();
        if (result != null)
        {
            await _context.UpdateFieldsAsync<EventDocument>("Favorites", result.Id, new Dictionary<FieldPath, object>()
                                            {
                                                { new FieldPath("Active"), false }
                                            });
        }
    }

    public async Task RemoveToFavorites(string favId)
    {
        FavoriteDocument? result = await _context.GetByIdAsync<FavoriteDocument>("Favorites", favId);
        if (result != null && result?.Active == true)
        {
            await _context.UpdateFieldsAsync<EventDocument>("Favorites", result.Id, new Dictionary<FieldPath, object>()
                                            {
                                                { new FieldPath("Active"), false }
                                            });
        }

    }

    public async Task<List<FavoriteResult>> GetAllUserFavoritesEvents(string userId)
    {
        return (from fav in await _context.GetByKeywordAsync<FavoriteDocument>("Favorites", "UserId", userId)
                where fav.Active == true
                select new FavoriteResult()
                {
                    Id = fav.Id,
                    Thumbnail = fav.Thumbnail,
                    Title = fav.Title,
                    Location = fav.Location,
                    EventDate = fav.EventDate

                }).ToList();
    }
}
