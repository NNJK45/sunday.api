using FirebaseAdmin.Auth;
using Google.Cloud.Firestore;
using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.Contact;
using SUNDAY.DAL.Models.Event;
using SUNDAY.DAL.Models.Location;
using SUNDAY.DAL.Models.Manager;
using SUNDAY.DTO.Manager.Requests;
using SUNDAY.DTO.Manager.Results;
using SUNDAY.REPOSITORIES.Managers.Interfaces;

namespace SUNDAY.REPOSITORIES.Managers
{
    public class ManagerRepository : IManagerRepository
    {
        private readonly FireStoreDBContext _context;

        public ManagerRepository(FireStoreDBContext context)
        {
            _context = context;
        }

        public async Task<bool> CheckProfileCompleted(string userId)
        {
            bool completed = false;
            ManagerDocument existingManager = await _context.GetByIdAsync<ManagerDocument>("Managers", userId);
            if (existingManager != null && existingManager.Deleted == false)
            {
                List<ContactDocument>? existingContacts = await _context.GetByKeywordAsync<ContactDocument>("Contacts", "UserId", userId);
                if (existingContacts != null && existingContacts.Count > 0)
                {
                    List<LocationDocument>? existingLocations = await _context.GetByKeywordAsync<LocationDocument>("Locations", "UserId", userId);
                    if (existingLocations != null && existingLocations.Count > 0)
                    {
                        completed = true;
                    }
                }
            }

            return completed;
        }

        public async Task<bool> Create(ManagerRequest request)
        {
            await FirebaseAuth.DefaultInstance.UpdateUserAsync(new UserRecordArgs()
            {
                Uid = request.UserId,
                DisplayName = request.FullName
            });

            return _context.CreateAsync("Managers", new ManagerDocument()
            {
                Id = request.Id,
                FullName = request.FullName,
                AccountType = request.AccountType,
                CompagnyName = request.CompagnyName,
                CompagnyType = request.CompagnyType,
                CreatedDate = DateTime.Now.ToUniversalTime(),
                ModifiedDate = DateTime.Now.ToUniversalTime(),
                Deleted = false
            }) != null;
        }

        public async Task<ManagerResult?> Get(string managerId)
        {
            ManagerResult? result = default;
            ManagerDocument? existingManager = await _context.GetByIdAsync<ManagerDocument>("Managers", managerId);

            existingManager = existingManager?.Deleted == false ? existingManager : new ManagerDocument();

            List<EventDocument>? existingEvents = await
                    _context.GetByKeywordAsync<EventDocument>("Events", "UserId", managerId);

            result = new ManagerResult()
            {
                IsCompany = existingManager?.CompagnyName != null && existingManager?.CompagnyName.Length > 0 ? true : false,
                CompagnyName = existingManager?.CompagnyName!,
                CompagnyType = existingManager?.CompagnyType!,
                TotalsEvents = existingEvents!.Count()
            };
            return result;
        }

        public Task<bool> Remove(string managerId)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> Update(ManagerRequest request)
        {
            bool updated = false;
            await FirebaseAuth.DefaultInstance.UpdateUserAsync(new UserRecordArgs()
            {
                Uid = request.UserId,
                DisplayName = request.FullName
            });
            Dictionary<FieldPath, object> updatedFields = new Dictionary<FieldPath, object>()
            {
                { new FieldPath("FullName"), request.FullName },
                 { new FieldPath("AccountType"), request.AccountType },
                  { new FieldPath("CompagnyType"), request.CompagnyType },
                   { new FieldPath("CompagnyName"), request.CompagnyName },
                { new FieldPath("ModifiedDate"), DateTime.Now.ToUniversalTime() },
                 { new FieldPath("Deleted"), false },
            };
            ManagerDocument? existingManager = await _context.GetByIdAsync<ManagerDocument>("Managers", request.Id);
            if (existingManager != null)
            {
                updated = await _context.UpdateFieldsAsync<ManagerDocument>("Managers", request.Id, updatedFields) != null;
            }
            else updated = await _context.CreateAsync<ManagerDocument>("Managers", new ManagerDocument()
            {
                Id = request.Id,
                AccountType = request.AccountType,
                FullName = request.FullName,
                CompagnyName = request.CompagnyName,
                CompagnyType = request.CompagnyType,
                CreatedDate = DateTime.Now.ToUniversalTime(),
                ModifiedDate = DateTime.Now.ToUniversalTime(),
                Deleted = false
            }) != null;

            return updated;
        }

        public async Task<bool> UpdateProfileImage(string userId, string thumbnail)
        {
            return await FirebaseAuth.DefaultInstance.UpdateUserAsync(new UserRecordArgs()
            {
                Uid = userId,
                PhotoUrl = thumbnail
            }) != null;
        }
    }
}
