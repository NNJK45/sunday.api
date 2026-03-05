using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.Account.Results;
using SUNDAY.REPOSITORIES.Accounts.Interfaces;
using SUNDAY.SECURITY.Validation;

namespace SUNDAY.API.Controllers
{
    [Route("api/accounts")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountsRepository _accountsRepository;
        public AccountsController(IAccountsRepository accountsRepository)
        {
            _accountsRepository = accountsRepository;
        }

        [HttpGet("user")]
        [APIKEYValidation]
        public async Task<AccountResult?> GetUserAccount([FromQuery] string userId)
        {
            AccountResult? result = default;
            try
            {
                result = await _accountsRepository.GetUserAccount(userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return result;
        }

        [HttpGet("edit")]
        public async Task<bool> Edit(string userId, double amount)
        {
            bool edited = false;
            try
            {
                //edited = await _accountsRepository.Edit(userId, amount, 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return edited;
        }
    }
}
