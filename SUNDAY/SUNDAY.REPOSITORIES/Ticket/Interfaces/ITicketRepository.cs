using SUNDAY.DTO.Ticket.Requests;
using SUNDAY.DTO.Ticket.Results;

namespace SUNDAY.REPOSITORIES.Ticket.Interfaces
{
    public interface ITicketRepository
    {
        public Task<bool> Create(TicketRequest request);
        public Task<List<TemplateResult>> GetUserTemplate(string userId, int pageNumber, int numberPerPage);
        public Task<List<TemplateResult>> GetTemplates(int pageNumber, int numberPerPage);
        public Task<List<TemplateResult>?> SearchUserTemplate(string userId, string key, string category, int pageNumber, int numberPerPage);
        public Task<List<TemplateResult>?> SearchTemplate(string key, string category, int pageNumber, int numberPerPage);
        public Task<bool> Delete(string titcketId);
    }
}
