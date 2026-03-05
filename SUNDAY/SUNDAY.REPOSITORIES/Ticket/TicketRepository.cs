using Google.Cloud.Firestore;
using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.Contact;
using SUNDAY.DAL.Models.Tickets;
using SUNDAY.DTO.Ticket.Requests;
using SUNDAY.DTO.Ticket.Results;
using SUNDAY.REPOSITORIES.Ticket.Interfaces;

namespace SUNDAY.REPOSITORIES.Ticket
{
    public class TicketRepository : ITicketRepository
    {
        private readonly FireStoreDBContext _context;
        public TicketRepository(FireStoreDBContext context
            )
        {
            _context = context;
        }


        public async Task<bool> Create(TicketRequest request)
        {
            TicketDocument ticket = new TicketDocument()
            {
                Id = Guid.NewGuid().ToString(),
                Category = request.Category,
                TicketTemplate = request.TicketTemplate,
                Description = string.Empty,
                UserId = request.UserId,
                Name = request.Name ?? "",
                CreatedDate = DateTime.Now.ToUniversalTime(),
                ModifiedDate = DateTime.Now.ToUniversalTime(),
                Deleted = false
            };
            return await _context.CreateAsync("Tickets", ticket) != null;
        }

        public async Task<bool> Delete(string ticketId)
        {
            Dictionary<FieldPath, object> updatedFields = new Dictionary<FieldPath, object>()
            {
                { new FieldPath("Deleted"), true },
                { new FieldPath("ModifiedDate"), DateTime.Now.ToUniversalTime() }
            };
            return await _context.UpdateFieldsAsync<ContactDocument>("Tickets", ticketId, updatedFields) != null;
        }

        public async Task<List<TemplateResult>> GetTemplates(int pageNumber, int numberPerPage)
        {
            return (from tp in await _context.GetByKeywordAsync<TicketDocument>("Tickets", "UserId", "", pageNumber, numberPerPage)
                    select new TemplateResult()
                    {
                        Id = tp.Id,
                        Name = tp.Name,
                        Category = tp.Category,
                        TicketTemplate = tp.TicketTemplate
                    }).ToList();
        }

        public async Task<List<TemplateResult>> GetUserTemplate(string userId, int pageNumber, int numberPerPage)
        {
            return (from tp in await _context.GetByKeywordAsync<TicketDocument>("Tickets", "UserId", userId, pageNumber, numberPerPage)
                    select new TemplateResult()
                    {
                        Id = tp.Id,
                        Name = tp.Name,
                        Category = tp.Category,
                        TicketTemplate = tp.TicketTemplate
                    }).ToList();
        }

        public async Task<List<TemplateResult>?> SearchTemplate(string key, string category, int pageNumber, int numberPerPage)
        {
            List<TicketDocument>? results = await _context.GetByKeywordAsync<TicketDocument>("Tickets", "UserId", "");
            if (results == null || results.Count == 0)
                return new List<TemplateResult>();
            if (!string.IsNullOrEmpty(key))
                results = (from ticket in results
                           where ticket.Name.ToLower().Trim().Contains(key.ToLower().Trim()) ||
                           ticket.Category.ToLower().Trim().Contains(key.ToLower().Trim())
                           select ticket
                              ).ToList();

            if (!string.IsNullOrEmpty(category))
                results = (from ticket in results
                           where ticket.Category.ToLower().Trim().Contains(category.ToLower().Trim())
                           select ticket
                              ).ToList();

            return (from tp in results
                    select new TemplateResult()
                    {
                        Id = tp.Id,
                        Name = tp.Name,
                        Category = tp.Category,
                        TicketTemplate = tp.TicketTemplate
                    }).ToList();
        }

        public async Task<List<TemplateResult>?> SearchUserTemplate(string userId, string key, string category, int pageNumber, int numberPerPage)
        {
            List<TicketDocument>? results = await _context.GetByKeywordAsync<TicketDocument>("Tickets", "UserId", userId);
            if (results == null || results.Count == 0)
                return null;
            if (!string.IsNullOrEmpty(key))
                results = (from ticket in results
                           where ticket.Name.ToLower().Trim().Contains(key.ToLower().Trim()) ||
                           ticket.Category.ToLower().Trim().Contains(key.ToLower().Trim())
                           select ticket
                              ).ToList();

            if (!string.IsNullOrEmpty(category))
                results = (from ticket in results
                           where ticket.Category.ToLower().Trim().Contains(category.ToLower().Trim())
                           select ticket
                              ).ToList();

            return (from tp in results
                    select new TemplateResult()
                    {
                        Id = tp.Id,
                        Name = tp.Name,
                        Category = tp.Category,
                        TicketTemplate = tp.TicketTemplate
                    }).ToList();
        }
    }
}
