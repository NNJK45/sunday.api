using Google.Cloud.Firestore;
using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.Event;
using SUNDAY.DAL.Models.Payment;
using SUNDAY.DAL.Models.Pricing;
using SUNDAY.DAL.Models.Reservation;
using SUNDAY.DTO.Pricing.Requests;
using SUNDAY.DTO.Pricing.Results;
using SUNDAY.REPOSITORIES.Pricing.Interfaces;

namespace SUNDAY.REPOSITORIES.Pricing
{
    public class PricingRepository : IPricingRepository
    {

        private readonly FireStoreDBContext _context;
        public PricingRepository(FireStoreDBContext context)
        {
            _context = context;
        }

        public async Task<PricingResults?> GetById(string pricingId)
        {
            PricingDocument? results = await _context.GetByIdAsync<PricingDocument>("Users Pricing", pricingId);
            if (results != null && !results.Deleted)
            {
                return new PricingResults()
                {
                    Id = results.Id,
                    Name = results.Name,
                    Price = results.Price,
                    Icon = results.Icon,
                    Color = results.Color,
                    Description = results.Description
                };
            }
            return null;
        }

        public async Task<bool> Create(PricingRequest newPricing)
        {
            return await _context.CreateAsync("Users Pricing", new PricingDocument()
            {
                Id = Guid.NewGuid().ToString(),
                UserId = newPricing.UserId,
                Name = newPricing.Name,
                Icon = newPricing.Icon,
                Color = newPricing.Color,
                Price = newPricing.Price,
                Description = newPricing.Description,
                CreatedDate = DateTime.Now.ToUniversalTime(),
                ModifiedDate = DateTime.Now.ToUniversalTime(),
                Deleted = false,
            }) != null;
        }

        public async Task<string> CreatePackage(PricingRequest newPricing)
        {
            string id = Guid.NewGuid().ToString();
            bool create = await _context.CreateAsync("Users Pricing", new PricingDocument()
            {
                Id = id,
                UserId = newPricing.UserId,
                Name = newPricing.Name,
                Icon = newPricing.Icon,
                Color = newPricing.Color,
                Price = newPricing.Price,
                Description = newPricing.Description,
                CreatedDate = DateTime.Now.ToUniversalTime(),
                ModifiedDate = DateTime.Now.ToUniversalTime(),
                Deleted = false,
            }) != null;

            return id;
        }

        public async Task<bool> Update(PricingResults updateRequest)
        {
            var existingPackage = await _context.GetByIdAsync<PricingDocument>("Users Pricing", updateRequest.Id!);

            if (existingPackage == null || existingPackage.Deleted)
                return false;

            var updatedFields = new Dictionary<FieldPath, object>();

            if (!string.IsNullOrEmpty(updateRequest.Name))
                updatedFields.Add(new FieldPath("Name"), updateRequest.Name);

            if (updateRequest.Price.HasValue)
                updatedFields.Add(new FieldPath("Price"), updateRequest.Price.Value);

            if (!string.IsNullOrEmpty(updateRequest.Icon))
                updatedFields.Add(new FieldPath("Icon"), updateRequest.Icon);

            if (!string.IsNullOrEmpty(updateRequest.Color))
                updatedFields.Add(new FieldPath("Color"), updateRequest.Color);

            if (!string.IsNullOrEmpty(updateRequest.Description))
                updatedFields.Add(new FieldPath("Description"), updateRequest.Description);


            return await _context.UpdateFieldsAsync<PricingDocument>("Users Pricing", updateRequest.Id!, updatedFields) != null;
        }


        public async Task<List<PricingResults>?> GetEventPricingPackage(string eventId)
        {
            List<PricingResults>? pricingPackages = default;
            EventDocument? results = await _context.GetByIdAsync<EventDocument>("Events", eventId);
            if (results != null)
            {
                List<string>? packages = results.EventPricingPackage;
                if (packages != null)
                {
                    List<PricingDocument> documents = new List<PricingDocument>();
                    foreach (string package in packages)
                    {
                        PricingDocument? doc = await _context.GetByIdAsync<PricingDocument>("Users Pricing", package);
                        if (doc != null)
                        {
                            documents.Add(doc);
                        }
                    }
                    pricingPackages = (from p in documents
                                       where p.Deleted == false
                                       select new PricingResults()
                                       {
                                           Id = p.Id,
                                           Name = p.Name,
                                           Price = p.Price,
                                           Icon = p.Icon,
                                           Color = p.Color,
                                           Description = p.Description
                                       }).OrderBy(t => t.Price).ToList();
                }
            }

            return pricingPackages;
        }



        public async Task<List<PricingResults>?> GetUserPricing(string userId)
        {
            List<PricingDocument>? results = await _context.GetByKeywordAsync<PricingDocument>("Users Pricing", "UserId", userId);
            return (from p in results
                    where p.Deleted == false && p.UserId == userId
                    select new PricingResults()
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Price = p.Price,
                        Icon = p.Icon,
                        Color = p.Color,
                        Description = p.Description
                    }).OrderBy(t => t.Price).ToList();
        }

        public async Task<List<PricingOptionResult>?> GetUserPricingOption(string userId)
        {
            List<PricingDocument>? results = await _context.GetByKeywordAsync<PricingDocument>("Users Pricing", "UserId", userId);
            return (from p in results
                    where p.Deleted == false && p.UserId == userId
                    select new PricingOptionResult()
                    {
                        Id = p.Id,
                        Name = p.Name,
                    }).ToList();
        }

        public async Task<bool> Remove(string userId, string packageId)
        {
            bool deleted = false;
            PricingDocument? existingPackage = await _context.GetByIdAsync<PricingDocument>("Users Pricing", packageId);
            if (existingPackage != null)
            {
                if (existingPackage.UserId == userId)
                {
                    List<ReservationDocument>? existingReservations = await _context.GetByKeywordAsync<ReservationDocument>("Event Reservations", "PricingPackage", packageId);
                    if (existingReservations != null)
                    {
                        int count = 0;
                        foreach (ReservationDocument reservation in existingReservations)
                        {
                            if (reservation.Paid == false)
                            {
                                List<PaymentDocument>? existingPaiements = await _context.GetByKeywordAsync<PaymentDocument>("Payments",
                                    "AppTransactionReference", reservation.Code!);
                                if (existingPaiements != null && existingPaiements.Count > 0)
                                {
                                    PaymentDocument? paiement = existingPaiements.FirstOrDefault();
                                    if (paiement != null && paiement.Paid == true)
                                    {
                                        count++;
                                    }
                                }

                            }
                        }
                        if (count == 0)
                        {
                            deleted = _context.UpdateFieldsAsync<PricingDocument>("Users Pricing", packageId, new Dictionary<Google.Cloud.Firestore.FieldPath, object>()
                                            {
                                                { new FieldPath("Deleted"), true }
                                            }) != null;
                        }
                    }
                    else
                    {
                        deleted = _context.UpdateFieldsAsync<PricingDocument>("Users Pricing", packageId, new Dictionary<Google.Cloud.Firestore.FieldPath, object>()
                                            {
                                                { new FieldPath("Deleted"), true }
                                            }) != null;
                    }
                }
            }
            return deleted;
        }
    }
}
