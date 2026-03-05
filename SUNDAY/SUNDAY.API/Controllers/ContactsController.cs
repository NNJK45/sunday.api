using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.Contact.Requests;
using SUNDAY.DTO.Contact.Results;
using SUNDAY.REPOSITORIES.Contacts.Interfaces;
using SUNDAY.SECURITY.Validation;

namespace SUNDAY.API.Controllers
{
    [Route("api/contacts")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly IContactRepository _contactRepository;
        public ContactsController(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }

        [HttpPost("create")]
        [APIKEYValidation]
        public async Task<bool?> Create([FromBody] ContactRequest request)
        {
            bool? created = false;
            try
            {
                created = await _contactRepository.Create(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return created;
        }

        [HttpGet("remove")]
        [APIKEYValidation]
        public async Task<bool?> Delete([FromQuery] string contactId)
        {
            bool? removed = false;
            try
            {
                removed = await _contactRepository.Delete(contactId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return removed;
        }

        [HttpGet("user/contact")]
        [APIKEYValidation]
        public async Task<ContactResult?> Get([FromQuery] string contactId)
        {
            ContactResult? result = null;
            try
            {
                result = await _contactRepository.Get(contactId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return result;
        }

        [HttpGet("user/contacts")]
        [APIKEYValidation]
        public async Task<List<ContactResult>?> GetAll([FromQuery] string userId)
        {
            List<ContactResult>? results = null;
            try
            {
                results = await _contactRepository.GetAll(userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return results;
        }
        [HttpGet("user/contacts/event")]
        [APIKEYValidation]
        public async Task<ContactResult?> GetUserContactEvent([FromQuery] string eventId)
        {
            ContactResult? result = null;
            try
            {
                result = await _contactRepository.GetUserContactEvent(eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return result;
        }

        [HttpPost("update")]
        [APIKEYValidation]
        public async Task<bool?> Update([FromBody] ContactRequest request)
        {
            bool? updated = false;
            try
            {
                updated = await _contactRepository.Update(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return updated;
        }
    }
}
