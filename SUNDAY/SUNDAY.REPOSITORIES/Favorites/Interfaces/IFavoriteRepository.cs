using SUNDAY.DTO.Favorites.Results;

namespace SUNDAY.REPOSITORIES.Favorites.Interfaces;

public interface IFavoriteRepository
{
    Task AddToFavorites(string userId, string eventId);
    Task RemoveToFavorites(string favId);
    Task<List<FavoriteResult>> GetAllUserFavoritesEvents(string userId);
    Task RemoveEventToFavorites(string userId, string eventId);
}
