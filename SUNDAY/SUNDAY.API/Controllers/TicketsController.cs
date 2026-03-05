using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.Ticket.Requests;
using SUNDAY.DTO.Ticket.Results;
using SUNDAY.REPOSITORIES.Ticket.Interfaces;
using SUNDAY.SECURITY.Validation;

namespace SUNDAY.API.Controllers
{
    [Route("api/tickets")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        private readonly ITicketRepository _ticketRepository;
        public TicketsController(ITicketRepository ticketRepository)
        {
            _ticketRepository = ticketRepository;
        }

        [HttpPost("create")]
        [APIKEYValidation]
        public async Task<bool> Create([FromBody] TicketRequest request)
        {
            bool created = false;
            try
            {
                created = await _ticketRepository.Create(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return await Task.FromResult(created);
        }

        [HttpGet("users/tickets")]
        [APIKEYValidation]
        public async Task<List<TemplateResult>?> GetUserTemplate(
            [FromQuery] string userId,
            [FromQuery] int pageNumber,
            [FromQuery] int numberPerPage)
        {
            List<TemplateResult>? results = default;
            try
            {
                results = await _ticketRepository.GetUserTemplate(userId, pageNumber, numberPerPage);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }


        [HttpGet("available/tickets")]
        [APIKEYValidation]
        public async Task<List<TemplateResult>?> GetTemplates(
            [FromQuery] int pageNumber,
            [FromQuery] int numberPerPage
            )
        {
            List<TemplateResult>? results = default;
            try
            {
                results = await _ticketRepository.GetTemplates(pageNumber, numberPerPage);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }

        [HttpGet("users/tickets/search")]
        [APIKEYValidation]
        public async Task<List<TemplateResult>?> SearchUserTemplate(
            [FromQuery] string userId,
            [FromQuery] string keyword = "",
            [FromQuery] string category = "",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int numberPerPage = 10)
        {
            List<TemplateResult>? results = default;
            try
            {
                results = await _ticketRepository.SearchUserTemplate(userId, keyword, category, pageNumber, numberPerPage);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }


        [HttpGet("available/tickets/search")]
        [APIKEYValidation]
        public async Task<List<TemplateResult>?> SearchTemplates(
            [FromQuery] string keyword = "",
            [FromQuery] string category = "",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int numberPerPage = 10
            )
        {
            List<TemplateResult>? results = default;
            try
            {
                results = await _ticketRepository.SearchTemplate(keyword, category, pageNumber, numberPerPage);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }

        [HttpGet("remove")]
        [APIKEYValidation]
        public async Task<bool> Remove(
           [FromQuery] string ticketId)
        {
            bool deleted = false;
            try
            {
                deleted = await _ticketRepository.Delete(ticketId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return deleted;
        }
    }
}
