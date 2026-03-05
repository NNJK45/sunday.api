using SUNDAY.DTO.Contact.Requests;
using SUNDAY.DTO.Contact.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUNDAY.REPOSITORIES.Contacts.Interfaces
{
    public interface IContactRepository
    {
        Task<bool?> Create(ContactRequest request);
        Task<bool?> Update(ContactRequest request);
        Task<bool?> Delete(string contactId);
        Task<ContactResult?> Get(string contactId);  
        Task<List<ContactResult>?> GetAll(string userId);
        Task<ContactResult?> GetUserContactEvent(string eventId);
    }
}
