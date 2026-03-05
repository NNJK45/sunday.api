using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.Withdraw.Requests;
using SUNDAY.REPOSITORIES.Withdraw.Interfaces;
using SUNDAY.SECURITY.Validation;

namespace SUNDAY.API.Controllers
{
    [Route("api/withdraws")]
    [ApiController]
    public class WithdrawsController : ControllerBase
    {
        private readonly IWithdrawRepository _withdrawsRepository;
        public WithdrawsController(IWithdrawRepository withdrawsRepository)
        {
            _withdrawsRepository = withdrawsRepository;
        }


        [HttpPost("initiate")]
        [APIKEYValidation]
        public async Task<bool?> ProccessWithdraws(WithdrawRequest request)
        {
            bool? result = default;
            try
            {
                result = await _withdrawsRepository.InitiateWithdrawAsync(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return result;
        }
    }
}
