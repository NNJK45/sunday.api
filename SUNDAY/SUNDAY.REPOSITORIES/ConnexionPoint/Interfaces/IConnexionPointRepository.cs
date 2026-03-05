using SUNDAY.DTO.SalePoint.Requests;
using SUNDAY.DTO.SalePoint.Results;

namespace SUNDAY.REPOSITORIES.SalesPoints.Interfaces
{
    public interface IConnexionPointRepository
    {
        Task<bool> Create(ConnexionPointRequest request);
        Task<bool> Remove(string userId, string pointId);
        Task<string> CreateConnexionPoint(ConnexionPointRequest request);
        Task<List<ConnexionPointResult>?> GetUserConnexionPoint(string userId);
        Task<List<ConnexionPointResult>?> GetEventConnexionPoint(string eventId);
        Task<ConnexionPointResult?> GetById(string connexionpointId);

        Task<bool> Update(ConnexionPointResult updateRequest);
    }
}
