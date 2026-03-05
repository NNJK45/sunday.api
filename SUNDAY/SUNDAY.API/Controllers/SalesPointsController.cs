using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.SalePoint.Requests;
using SUNDAY.DTO.SalePoint.Results;
using SUNDAY.REPOSITORIES.SalesPoints.Interfaces;
using SUNDAY.SECURITY.Validation;

namespace SUNDAY.API.Controllers
{
    [Route("api/points")]
    [ApiController]
    public class SalesPointsController : ControllerBase
    {
        private readonly ISalesPointsRepository _salesPointsRepository;
        public SalesPointsController(ISalesPointsRepository salesPointsRepository)
        {
            _salesPointsRepository = salesPointsRepository;
        }

        [HttpPost("create")]
        [APIKEYValidation]
        public async Task<bool> Create([FromBody] SalePointRequest request)
        {
            bool created = false;
            try
            {
                created = await _salesPointsRepository.Create(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return created;
        }

        [HttpPost("create/sale-point")]
        [APIKEYValidation]
        public async Task<string> CreateSalePoint([FromBody] SalePointRequest request)
        {
            string id = string.Empty;
            try
            {
                id = await _salesPointsRepository.CreateSalePoint(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return id;
        }

        [HttpGet("event/sale-point")]
        [APIKEYValidation]
        public async Task<List<SalePointResult>?> GetEventSalePoint([FromQuery] string eventId)
        {
            List<SalePointResult>? salesPoints = default;
            try
            {
                salesPoints = await _salesPointsRepository.GetEventSalePoint(eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return salesPoints;
        }

        [HttpGet("user")]
        [APIKEYValidation]
        public async Task<List<SalePointResult>?> GetUserSalePoint([FromQuery] string userId)
        {
            List<SalePointResult>? salesPoints = default;
            try
            {
                salesPoints = await _salesPointsRepository.GetUserSalePoint(userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return salesPoints;
        }

        [HttpGet("remove")]
        [APIKEYValidation]
        public async Task<bool> Remove([FromQuery] string userId, [FromQuery] string pointId)
        {
            bool deleted = false;
            try
            {
                deleted = await _salesPointsRepository.Remove(userId, pointId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return deleted;
        }

        [HttpGet("single")]
        [APIKEYValidation]
        public async Task<SalePointResult?> GetById([FromQuery] string salepointId)
        {
            SalePointResult? result = default;
            try
            {
                result = await _salesPointsRepository.GetById(salepointId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return result;
        }

        [HttpPut("update")]
        [APIKEYValidation]
        public async Task<IActionResult> UpdateSalesPoint([FromBody] SalePointResult request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Id))
                return BadRequest("Requête invalide.");

            var existingPoint = await _salesPointsRepository.GetById(request.Id);
            if (existingPoint == null)
                return NotFound("Le point de vente est introuvable.");

            // Mise à jour des champs
            existingPoint.Name = request.Name;
            existingPoint.Address = request.Address;
            existingPoint.Place = request.Place;
            existingPoint.City = request.City;

            await _salesPointsRepository.Update(existingPoint);

            return Ok(true);
        }


    }
}
