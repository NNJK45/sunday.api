using Google.Cloud.Firestore;
using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.Contact;
using SUNDAY.DAL.Models.Event;
using SUNDAY.DTO.Contact.Requests;
using SUNDAY.DTO.Contact.Results;
using SUNDAY.REPOSITORIES.Contacts.Interfaces;

namespace SUNDAY.REPOSITORIES.Contacts
{
    public class ContactRepository : IContactRepository
    {
        private readonly FireStoreDBContext _context;
        public ContactRepository(FireStoreDBContext context)
        {
            _context = context;
        }

        public async Task<bool?> Create(ContactRequest request)
        {
            ContactDocument contact = new ContactDocument()
            {
                Id = Guid.NewGuid().ToString(),
                PhoneNumber = request.PhoneNumber,
                EmailAddress = request.EmailAddress,
                WhatsAppPhoneNumber = request.WhatsAppPhoneNumber,
                UseToContactMe = request.UseToContactMe,
                UserId = request.UserId,
                CreatedDate = DateTime.Now.ToUniversalTime(),
                ModifiedDate = DateTime.Now.ToUniversalTime(),
                Deleted = false
            };
            return await _context.CreateAsync("Contacts", contact) != null;
        }

        public async Task<bool?> Delete(string contactId)
        {
            Dictionary<FieldPath, object> updatedFields = new Dictionary<FieldPath, object>()
            {
                { new FieldPath("Deleted"), true },
                { new FieldPath("ModifiedDate"), DateTime.Now.ToUniversalTime() }
            };
            return await _context.UpdateFieldsAsync<ContactDocument>("Contacts", contactId, updatedFields) != null;
        }

        public async Task<ContactResult?> Get(string contactId)
        {
            ContactDocument existingContact = await _context.GetByIdAsync<ContactDocument>("Contacts", contactId);
            return new ContactResult()
            {
                Id = existingContact.Id,
                PhoneNumber = existingContact.PhoneNumber,
                EmailAddress = existingContact.EmailAddress,
                WhatsAppPhoneNumber = existingContact.WhatsAppPhoneNumber,
                UseToContactMe = existingContact.UseToContactMe
            };
        }

        public async Task<List<ContactResult>?> GetAll(string userId)
        {
            return (from contact in await _context.GetByKeywordAsync<ContactDocument>("Contacts", "UserId", userId)
                    select new ContactResult()
                    {
                        Id = contact.Id,
                        PhoneNumber = contact.PhoneNumber,
                        EmailAddress = contact.EmailAddress,
                        UseToContactMe = contact.UseToContactMe,
                        WhatsAppPhoneNumber = contact.WhatsAppPhoneNumber
                    }).ToList();
        }

        public async Task<ContactResult?> GetUserContactEvent(string eventId)
        {
            ContactResult results = new ContactResult();
            EventDocument existingEvent = await _context.GetByIdAsync<EventDocument>("Events", eventId);
            if (existingEvent != null)
            {
                results = (from contact in await _context.GetByKeywordAsync<ContactDocument>("Contacts", "UserId", existingEvent.UserId!)
                           where contact.UseToContactMe == true
                           select new ContactResult()
                           {
                               Id = contact.Id,
                               PhoneNumber = contact.PhoneNumber,
                               EmailAddress = contact.EmailAddress,
                               UseToContactMe = contact.UseToContactMe,
                               WhatsAppPhoneNumber = contact.WhatsAppPhoneNumber
                           }).FirstOrDefault()!;
            }
            return results;
        }

        public async Task<bool?> Update(ContactRequest request)
        {
            Dictionary<FieldPath, object> updatedFields = new Dictionary<FieldPath, object>()
            {
                { new FieldPath("PhoneNumber"), request.PhoneNumber },
                 { new FieldPath("EmailAddress"), request.EmailAddress },
                  { new FieldPath("WhatsAppPhoneNumber"), request.WhatsAppPhoneNumber },
                   { new FieldPath("UseToContactMe"), request.UseToContactMe },
                { new FieldPath("ModifiedDate"), DateTime.Now.ToUniversalTime() }
            };
            return await _context.UpdateFieldsAsync<ContactDocument>("Contacts", request.Id, updatedFields) != null;
        }

    }
}
