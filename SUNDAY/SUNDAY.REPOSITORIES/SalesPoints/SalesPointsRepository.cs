using Google.Cloud.Firestore;
using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.Event;
using SUNDAY.DAL.Models.SalesPoints;
using SUNDAY.DTO.SalePoint.Requests;
using SUNDAY.DTO.SalePoint.Results;
using SUNDAY.REPOSITORIES.SalesPoints.Interfaces;

namespace SUNDAY.REPOSITORIES.SalesPoints
{
    public class SalesPointsRepository : ISalesPointsRepository
    {
        private readonly FireStoreDBContext _context;
        public SalesPointsRepository(FireStoreDBContext context)
        {
            _context = context;
        }
        public async Task<bool> Create(SalePointRequest request)
        {
            return await _context.CreateAsync("Sales Points", new SalesPointsDocument()
            {
                Id = Guid.NewGuid().ToString(),
                UserId = request.UserId,
                Name = request.Name,
                Address = request.Address,
                Place = request.Place,
                City = request.City,
                CreatedDate = DateTime.Now.ToUniversalTime(),
                ModifiedDate = DateTime.Now.ToUniversalTime(),
                Deleted = false,
            }) != null;
        }

        public async Task<string> CreateSalePoint(SalePointRequest request)
        {
            string id = Guid.NewGuid().ToString();
            bool create = await _context.CreateAsync("Sales Points", new SalesPointsDocument()
            {
                Id = id,
                UserId = request.UserId,
                Name = request.Name,
                Address = request.Address,
                Place = request.Place,
                City = request.City,
                CreatedDate = DateTime.Now.ToUniversalTime(),
                ModifiedDate = DateTime.Now.ToUniversalTime(),
                Deleted = false,
            }) != null;

            return id;
        }

        public async Task<List<SalePointResult>?> GetEventSalePoint(string eventId)
        {
            List<SalePointResult>? salesPoints = default;
            EventDocument? results = await _context.GetByIdAsync<EventDocument>("Events", eventId);
            if (results != null)
            {
                List<string>? points = results.EventSalePoint;
                if (points != null)
                {
                    List<SalesPointsDocument> documents = new List<SalesPointsDocument>();
                    foreach (string point in points)
                    {
                        SalesPointsDocument? doc = await _context.GetByIdAsync<SalesPointsDocument>("Sales Points", point);
                        if (doc != null)
                        {
                            documents.Add(doc);
                        }
                    }
                    salesPoints = (from p in documents
                                   where p.Deleted == false
                                   select new SalePointResult()
                                   {
                                       Id = p.Id,
                                       Name = p.Name,
                                       Address = p.Address,
                                       City = p.City,
                                       Place = p.Place,
                                   }).OrderBy(t => t.Name).ToList();
                }
            }

            return salesPoints;
        }

        public async Task<List<SalePointResult>?> GetUserSalePoint(string userId)
        {
            List<SalesPointsDocument>? results = await _context.GetByKeywordAsync<SalesPointsDocument>("Sales Points", "UserId", userId);
            return (from p in results
                    where p.Deleted == false && p.UserId == userId
                    select new SalePointResult()
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Address = p.Address,
                        City = p.City,
                        Place = p.Place,
                    }).OrderBy(t => t.Name).ToList();
        }

        public async Task<bool> Remove(string userId, string pointId)
        {
            bool deleted = false;
            SalesPointsDocument? existingPoint = await _context
                .GetByIdAsync<SalesPointsDocument>("Sales Points", pointId);
            if (existingPoint?.UserId == userId)
            {
                deleted = _context
                    .UpdateFieldsAsync<SalesPointsDocument>("Sales Points", pointId, new Dictionary<FieldPath, object>()
                                            {
                                                { new FieldPath("Deleted"), true }
                                            }) != null;
            }
            return deleted;
        }

        public async Task<SalePointResult?> GetById(string salepointId)
        {
            SalesPointsDocument? result = await _context.GetByIdAsync<SalesPointsDocument>("Sales Points", salepointId);
            if (result != null && !result.Deleted)
            {
                return new SalePointResult()
                {
                    Id = result.Id,
                    Name = result.Name,
                    Address = result.Address,
                    Place = result.Place,
                    City = result.City,
                };
            }
            return null;
        }

        public async Task<bool> Update(SalePointResult updateRequest)
        {
            var existingPoint = await _context.GetByIdAsync<SalesPointsDocument>("Sales Points", updateRequest.Id!);

            if (existingPoint == null || existingPoint.Deleted)
                return false;

            var updatedFields = new Dictionary<FieldPath, object>();

            if (!string.IsNullOrEmpty(updateRequest.Name))
                updatedFields.Add(new FieldPath("Name"), updateRequest.Name);

            if (!string.IsNullOrEmpty(updateRequest.Address))
                updatedFields.Add(new FieldPath("Address"), updateRequest.Address);

            if (!string.IsNullOrEmpty(updateRequest.Place))
                updatedFields.Add(new FieldPath("Place"), updateRequest.Place);

            if (!string.IsNullOrEmpty(updateRequest.City))
                updatedFields.Add(new FieldPath("City"), updateRequest.City);

            return await _context.UpdateFieldsAsync<SalesPointsDocument>("Sales Points", updateRequest.Id!, updatedFields) != null;
        }


    }
}
