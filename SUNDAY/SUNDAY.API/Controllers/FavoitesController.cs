using Hangfire;
using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.Favorites.Results;
using SUNDAY.REPOSITORIES.Favorites.Interfaces;
using SUNDAY.SECURITY.Validation;

namespace SUNDAY.API.Controllers
{
    [Route("api/favorites")]
    [ApiController]
    public class FavoitesController : ControllerBase
    {
        private readonly IFavoriteRepository _favoiteRepository;
        public FavoitesController(IFavoriteRepository favoiteRepository)
        {
            _favoiteRepository = favoiteRepository;
        }


        [HttpGet("add")]
        [APIKEYValidation]
        public async Task<bool> AddToFavorites([FromQuery] string userId, [FromQuery] string eventId)
        {
            try
            {
                BackgroundJob.Enqueue(() => _favoiteRepository.AddToFavorites(userId, eventId));
                //await _favoiteRepository.AddToFavorites(userId, eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return true;
        }

        [HttpGet("remove/event")]
        [APIKEYValidation]
        public async Task<bool> RemoveEventToFavorites([FromQuery] string userId, [FromQuery] string eventId)
        {
            try
            {
                BackgroundJob.Enqueue(() => _favoiteRepository.RemoveEventToFavorites(userId, eventId));
                //await _favoiteRepository.AddToFavorites(userId, eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return true;
        }


        [HttpGet("remove")]
        [APIKEYValidation]
        public async Task<bool> RemoveToFavorites([FromQuery] string favId)
        {
            try
            {
                BackgroundJob.Enqueue(() => _favoiteRepository.RemoveToFavorites(favId));
                //await _favoiteRepository.RemoveToFavorites(favId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return true;
        }

        [HttpGet("user")]
        [APIKEYValidation]
        public async Task<List<FavoriteResult>?> GetAllUserFavoritesEvents([FromQuery] string userId)
        {
            List<FavoriteResult>? results = default;
            try
            {
                results = await _favoiteRepository.GetAllUserFavoritesEvents(userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }
    }
}
