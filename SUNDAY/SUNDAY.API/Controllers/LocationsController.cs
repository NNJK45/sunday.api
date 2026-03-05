using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.Contact.Requests;
using SUNDAY.DTO.Contact.Results;
using SUNDAY.DTO.Location.Requests;
using SUNDAY.DTO.Location.Results;
using SUNDAY.REPOSITORIES.Contacts.Interfaces;
using SUNDAY.REPOSITORIES.Locations.Interfaces;
using SUNDAY.SECURITY.Validation;

namespace SUNDAY.API.Controllers
{
    [Route("api/locations")]
    [ApiController]
    public class LocationsController : ControllerBase
    {
        private readonly ILocationRepository _locationRepository;
        public LocationsController(ILocationRepository locationRepository)
        {
            _locationRepository = locationRepository;
        }

        [HttpPost("create")]
        [APIKEYValidation]
        public async Task<bool?> Create([FromBody] LocationRequest request)
        {
            bool? created = false;
            try
            {
                created = await _locationRepository.Create(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return created;
        }

        [HttpGet("remove")]
        [APIKEYValidation]
        public async Task<bool?> Delete([FromQuery] string locationId)
        {
            bool? removed = false;
            try
            {
                removed = await _locationRepository.Delete(locationId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return removed;
        }

        [HttpGet("user/location")]
        [APIKEYValidation]
        public async Task<LocationResult?> Get([FromQuery] string locationId)
        {
            LocationResult? result = null;
            try
            {
                result = await _locationRepository.Get(locationId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return result;
        }

        [HttpGet("user/locations")]
        [APIKEYValidation]
        public async Task<List<LocationResult>?> GetAll([FromQuery] string userId)
        {
            List<LocationResult>? results = null;
            try
            {
                results = await _locationRepository.GetAll(userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return results;
        }

        [HttpPost("update")]
        [APIKEYValidation]
        public async Task<bool?> Update([FromBody] LocationRequest request)
        {
            bool? updated = false;
            try
            {
                updated = await _locationRepository.Update(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return updated;
        }
    }
}
