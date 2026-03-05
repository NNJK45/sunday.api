using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.SalePoint.Requests;
using SUNDAY.DTO.SalePoint.Results;
using SUNDAY.REPOSITORIES.SalesPoints;
using SUNDAY.REPOSITORIES.SalesPoints.Interfaces;
using SUNDAY.SECURITY.Validation;

namespace SUNDAY.API.Controllers
{
    [Route("api/connexions-points")]
    [ApiController]
    public class ConnexionsPointsController : ControllerBase
    {
        private readonly IConnexionPointRepository _connexionPointRepository;
        public ConnexionsPointsController(IConnexionPointRepository connexionPointRepository)
        {
            _connexionPointRepository = connexionPointRepository;
        }

        [HttpPost("create")]
        [APIKEYValidation]
        public async Task<bool> Create([FromBody] ConnexionPointRequest request)
        {
            bool created = false;
            try
            {
                created = await _connexionPointRepository.Create(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return created;
        }

        [HttpPost("create/connexion-point")]
        [APIKEYValidation]
        public async Task<string> CreateConnexionPoint([FromBody] ConnexionPointRequest request)
        {
            string id = string.Empty;
            try
            {
                id = await _connexionPointRepository.CreateConnexionPoint(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return id;
        }

        [HttpGet("event/connexion-point")]
        [APIKEYValidation]
        public async Task<List<ConnexionPointResult>?> GetEventConnexionPoint([FromQuery] string eventId)
        {
            List<ConnexionPointResult>? connexionsPoints = default;
            try
            {
                connexionsPoints = await _connexionPointRepository.GetEventConnexionPoint(eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return connexionsPoints;
        }

        [HttpGet("user")]
        [APIKEYValidation]
        public async Task<List<ConnexionPointResult>?> GetUserConnexionPoint([FromQuery] string userId)
        {
            List<ConnexionPointResult>? connexionsPoints = default;
            try
            {
                connexionsPoints = await _connexionPointRepository.GetUserConnexionPoint(userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return connexionsPoints;
        }

        [HttpGet("remove")]
        [APIKEYValidation]
        public async Task<bool> Remove([FromQuery] string userId, [FromQuery] string pointId)
        {
            bool deleted = false;
            try
            {
                deleted = await _connexionPointRepository.Remove(userId, pointId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return deleted;
        }

        [HttpGet("single")]
        [APIKEYValidation]
        public async Task<ConnexionPointResult?> GetById([FromQuery] string connexionpointId)
        {
            ConnexionPointResult? result = default;
            try
            {
                result = await _connexionPointRepository.GetById(connexionpointId);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            } 
            
            return result;
        }

        [HttpPut("update")]
        [APIKEYValidation]
        public async Task<IActionResult> UpdateConnexionsPoint([FromBody] ConnexionPointResult request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Id))
                return BadRequest("Requête invalide.");

            var existingPoint = await _connexionPointRepository.GetById(request.Id);
            if (existingPoint == null)
                return NotFound("Le point de connexion est introuvable.");

            // Mise à jour des champs
            existingPoint.Name = request.Name;
            existingPoint.Address = request.Address;
            existingPoint.Place = request.Place;
            existingPoint.City = request.City;

            await _connexionPointRepository.Update(existingPoint);

            return Ok(true);
        }


    }
}
