using Google.Cloud.Firestore;
using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.Contact;
using SUNDAY.DAL.Models.Location;
using SUNDAY.DTO.Location.Requests;
using SUNDAY.DTO.Location.Results;
using SUNDAY.REPOSITORIES.Locations.Interfaces;

namespace SUNDAY.REPOSITORIES.Locations;

public class LocationRepository : ILocationRepository
{
    private readonly FireStoreDBContext _context;
    public LocationRepository(FireStoreDBContext context)
    {
        _context = context;
    }


    public async Task<bool?> Create(LocationRequest request)
    {
        LocationDocument location = new LocationDocument()
        {
            Id = Guid.NewGuid().ToString(),
            Country = request.Country,
            City = request.City,
            Address = request.Address,
            PostalCode = request.PostalCode,
            UserId = request.UserId,
            CreatedDate = DateTime.Now.ToUniversalTime(),
            ModifiedDate = DateTime.Now.ToUniversalTime(),
            Deleted = false
        };
        return await _context.CreateAsync("Locations", location) != null;
    }

    public async Task<bool?> Delete(string locationId)
    {
        Dictionary<FieldPath, object> updatedFields = new Dictionary<FieldPath, object>()
        {
            { new FieldPath("Deleted"), true },
            { new FieldPath("ModifiedDate"), DateTime.Now.ToUniversalTime() }
        };
        return await _context.UpdateFieldsAsync<ContactDocument>("Locations", locationId, updatedFields) != null;
    }

    public async Task<LocationResult?> Get(string locationId)
    {
        LocationDocument existingLocation = await _context.GetByIdAsync<LocationDocument>("Locations", locationId);
        return new LocationResult()
        {
            Id = existingLocation.Id,
            Country = existingLocation.Country,
            City = existingLocation.City,
            Address = existingLocation.Address,
            PostalCode = existingLocation.PostalCode
        };
    }

    public async Task<List<LocationResult>?> GetAll(string userId)
    {
        return (from contact in await _context.GetByKeywordAsync<LocationDocument>("Locations", "UserId", userId)
                select new LocationResult()
                {
                    Id = contact.Id,
                    Country = contact.Country,
                    City = contact.City,
                    Address = contact.Address,
                    PostalCode = contact.PostalCode
                }).ToList();
    }

    public async Task<bool?> Update(LocationRequest request)
    {
        Dictionary<FieldPath, object> updatedFields = new Dictionary<FieldPath, object>()
        {
            { new FieldPath("Country"), request.Country },
             { new FieldPath("City"), request.City },
              { new FieldPath("Address"), request.Address },
               { new FieldPath("PostalCode"), request.PostalCode },
            { new FieldPath("ModifiedDate"), DateTime.Now.ToUniversalTime() }
        };
        return await _context.UpdateFieldsAsync<ContactDocument>("Locations", request.Id, updatedFields) != null;
    }
}
