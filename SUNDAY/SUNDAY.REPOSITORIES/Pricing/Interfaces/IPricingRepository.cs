using SUNDAY.DTO.Pricing.Requests;
using SUNDAY.DTO.Pricing.Results;

namespace SUNDAY.REPOSITORIES.Pricing.Interfaces
{
    public interface IPricingRepository
    {
        Task<bool> Create(PricingRequest newPricing);
        Task<bool> Remove(string userId, string packageId);
        Task<string> CreatePackage(PricingRequest newPricing);
        Task<List<PricingResults>?> GetUserPricing(string userId);
        Task<List<PricingOptionResult>?> GetUserPricingOption(string userId);
        Task<List<PricingResults>?> GetEventPricingPackage(string eventId);
        Task<bool> Update(PricingResults updatedPricing);
        Task<PricingResults?> GetById(string pricingId);


    }
}
