using SUNDAY.DTO.Contact.Requests;
using SUNDAY.DTO.Contact.Results;
using SUNDAY.DTO.Location.Requests;
using SUNDAY.DTO.Location.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUNDAY.REPOSITORIES.Locations.Interfaces
{
    public interface ILocationRepository
    {
        Task<bool?> Create(LocationRequest request);
        Task<bool?> Update(LocationRequest request);
        Task<bool?> Delete(string locationId);
        Task<LocationResult?> Get(string locationId);
        Task<List<LocationResult>?> GetAll(string userId);
    }
}
