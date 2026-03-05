using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.Commission.Results;
using SUNDAY.REPOSITORIES.Categories.Interfaces;
using SUNDAY.REPOSITORIES.Commissions.Interfaces;
using SUNDAY.SECURITY.Validation;

namespace SUNDAY.API.Controllers
{
    [Route("api/commissions")]
    [ApiController]
    public class CommissionsController : ControllerBase
    {
        private readonly ICommissionRepository _commissionRepository;
        public CommissionsController(ICommissionRepository commissionRepository)
        {
            _commissionRepository = commissionRepository;
        }

        [HttpGet("commissions")]
        [APIKEYValidation]
        public async Task<List<CommissionResult>?> Get()
        {

            List<CommissionResult>? result = default;
            try
            {
                result = await _commissionRepository.Get();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return await Task.FromResult(result);
        }
    }
}
