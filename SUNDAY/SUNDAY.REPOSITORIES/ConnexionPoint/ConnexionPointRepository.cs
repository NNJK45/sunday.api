using Google.Cloud.Firestore;
using Newtonsoft.Json;
using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.ConnexionsPoints;
using SUNDAY.DAL.Models.Event;
using SUNDAY.DAL.Models.SalesPoints;
using SUNDAY.DTO.SalePoint.Requests;
using SUNDAY.DTO.SalePoint.Results;
using SUNDAY.REPOSITORIES.SalesPoints.Interfaces;

namespace SUNDAY.REPOSITORIES.SalesPoints
{
    public class ConnexionPointRepository : IConnexionPointRepository
    {
        private readonly FireStoreDBContext _context;
        public ConnexionPointRepository(FireStoreDBContext context)
        {
            _context = context;
        }
        public async Task<bool> Create(ConnexionPointRequest request)
        {
            return await _context.CreateAsync("Connexions Points", new ConnexionPointDocument()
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

        public async Task<string> CreateConnexionPoint(ConnexionPointRequest request)
        {
            string id = Guid.NewGuid().ToString();
            bool create = await _context.CreateAsync("Connexions Points", new ConnexionPointDocument()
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

        public async Task<List<ConnexionPointResult>?> GetEventConnexionPoint(string eventId)
        {
            List<ConnexionPointResult>? connexionPointPoints = default;
            EventDocument? results = await _context.GetByIdAsync<EventDocument>("Events", eventId);
            if (results != null)
            {
                List<string>? points = results.EventConnexionPoint;
                if (points != null)
                {
                    List<ConnexionPointDocument> documents = new List<ConnexionPointDocument>();
                    foreach (string point in points)
                    {
                        ConnexionPointDocument? doc = await _context.GetByIdAsync<ConnexionPointDocument>("Connexions Points", point);
                        if (doc != null)
                        {
                            documents.Add(doc);
                        }
                    }
                    connexionPointPoints = (from p in documents
                                            where p.Deleted == false
                                            select new ConnexionPointResult()
                                            {
                                                Id = p.Id,
                                                Name = p.Name,
                                                Address = p.Address,
                                                City = p.City,
                                                Place = p.Place,
                                            }).OrderBy(t => t.Name).ToList();
                }
            }

            return connexionPointPoints;
        }

        public async Task<List<ConnexionPointResult>?> GetUserConnexionPoint(string userId)
        {
            List<SalesPointsDocument>? results = await _context.GetByKeywordAsync<SalesPointsDocument>("Connexions Points", "UserId", userId);
            return (from p in results
                    where p.Deleted == false && p.UserId == userId
                    select new ConnexionPointResult()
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
            ConnexionPointDocument? existingPoint = await _context
                .GetByIdAsync<ConnexionPointDocument>("Connexions Points", pointId);
            if (existingPoint?.UserId == userId)
            {
                deleted = _context
                    .UpdateFieldsAsync<ConnexionPointDocument>("Connexions Points", pointId, new Dictionary<FieldPath, object>()
                                            {
                                                { new FieldPath("Deleted"), true }
                                            }) != null;
            }
            return deleted;
        }

        public async Task<ConnexionPointResult?> GetById(string connexionpointId)
        {
            ConnexionPointDocument? result = await _context.GetByIdAsync<ConnexionPointDocument>("Connexions Points", connexionpointId);
            Console.WriteLine(JsonConvert.SerializeObject(result));
            if (result != null && !result.Deleted)
            {
                return new ConnexionPointResult()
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

        public async Task<bool> Update(ConnexionPointResult updateRequest)
        {
            var existingPoint = await _context.GetByIdAsync<ConnexionPointDocument>("Connexions Points", updateRequest.Id!);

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

            return await _context.UpdateFieldsAsync<ConnexionPointDocument>("Connexions Points", updateRequest.Id!, updatedFields) != null;
        }
    }
}
