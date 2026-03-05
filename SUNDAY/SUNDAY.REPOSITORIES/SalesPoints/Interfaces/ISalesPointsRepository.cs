using SUNDAY.DTO.Pricing.Results;
using SUNDAY.DTO.SalePoint.Requests;
using SUNDAY.DTO.SalePoint.Results;

namespace SUNDAY.REPOSITORIES.SalesPoints.Interfaces
{
    public interface ISalesPointsRepository
    {
        Task<bool> Create(SalePointRequest request);
        Task<bool> Remove(string userId, string pointId);
        Task<string> CreateSalePoint(SalePointRequest request);
        Task<List<SalePointResult>?> GetUserSalePoint(string userId);
        Task<List<SalePointResult>?> GetEventSalePoint(string eventId);
        Task<SalePointResult?> GetById(string salepointId);
        Task<bool> Update(SalePointResult updateRequest);
    }

}
