using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.Pricing.Requests;
using SUNDAY.DTO.Pricing.Results;
using SUNDAY.REPOSITORIES.Pricing.Interfaces;
using SUNDAY.SECURITY.Validation;

namespace SUNDAY.API.Controllers
{
    [Route("api/pricing")]
    [ApiController]
    public class PricingController : ControllerBase
    {
        private readonly IPricingRepository _pricingRepository;
        public PricingController(IPricingRepository pricingRepository)
        {
            _pricingRepository = pricingRepository;
        }

        [HttpPost("create")]
        [APIKEYValidation]
        public async Task<bool> Create([FromBody] PricingRequest newPricing)
        {
            bool created = false;
            try
            {
                created = await _pricingRepository.Create(newPricing);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return created;
        }

        [HttpPost("create/pricing/package")]
        [APIKEYValidation]
        public async Task<string> CreatePackage([FromBody] PricingRequest newPricing)
        {
            string id = "";
            try
            {
                id = await _pricingRepository.CreatePackage(newPricing);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return await Task.FromResult(id);
        }
        [HttpGet("user/pricing")]
        [APIKEYValidation]
        public async Task<List<PricingResults>?> GetUserPricing([FromQuery] string userId)
        {
            List<PricingResults>? results = default;
            try
            {
                results = await _pricingRepository.GetUserPricing(userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return await Task.FromResult(results);
        }

        [HttpGet("user/pricing/option")]
        [APIKEYValidation]
        public async Task<List<PricingOptionResult>?> GetUserPricingOption([FromQuery] string userId)
        {
            List<PricingOptionResult>? results = default;
            try
            {
                results = await _pricingRepository.GetUserPricingOption(userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return await Task.FromResult(results);
        }

        [HttpGet("event/pricing")]
        [APIKEYValidation]
        public async Task<List<PricingResults>?> GetEventPricingPackage([FromQuery] string eventId)
        {
            List<PricingResults>? results = default;
            try
            {
                results = await _pricingRepository.GetEventPricingPackage(eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return await Task.FromResult(results);
        }

        [HttpGet("delete")]
        [APIKEYValidation]
        public async Task<bool> Remove([FromQuery] string userId, [FromQuery] string packageId)
        {
            bool deleted = false;
            try
            {
                deleted = await _pricingRepository.Remove(userId, packageId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return deleted;
        }

        [HttpPut("update/pricing/package")]
        [APIKEYValidation]

        public async Task<IActionResult> UpdatePricing([FromBody] PricingResults request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Id))
                return BadRequest("Requête invalide.");

            var existingPricing = await _pricingRepository.GetById(request.Id);
            if (existingPricing == null)
                return NotFound("Le forfait est introuvable.");

            // Mise à jour des champs
            existingPricing.Name = request.Name;
            existingPricing.Price = request.Price ?? 0;
            existingPricing.Color = request.Color;
            existingPricing.Icon = request.Icon;
            existingPricing.Description = request.Description;

            await _pricingRepository.Update(existingPricing);

            

            return Ok(true);
        }


        [HttpGet("single")]
        [APIKEYValidation]
        public async Task<PricingResults?> GetById([FromQuery] string pricingId)
        {
            PricingResults? results = default;
            try
            {
                results = await _pricingRepository.GetById(pricingId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return (results);

        }
    }
}
