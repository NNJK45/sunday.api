using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.SubAccount.Requests;
using SUNDAY.DTO.SubAccount.Results;
using SUNDAY.REPOSITORIES.SubAccount.Interfaces;
using SUNDAY.SECURITY.Validation;

namespace SUNDAY.API.Controllers
{
    [Route("api/subaccount")]
    [ApiController]
    public class SubAccountController : ControllerBase
    {
        private readonly ISubAccountRepository _subAccountRepository;
        public SubAccountController(ISubAccountRepository subAccountRepository)
        {
            _subAccountRepository = subAccountRepository;
        }

        [HttpPost("create")]
        [APIKEYValidation]
        public async Task<EditSubAccountResult?> Create([FromBody] EditSubAccountRequest request)
        {
            EditSubAccountResult? result = null;
            try
            {
                result = await _subAccountRepository.Create(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return result;
        }



        [HttpPost("update")]
        [APIKEYValidation]
        public async Task<bool> Update([FromBody] EditSubAccountRequest request)
        {
            bool updated = false;
            try
            {
                updated = await _subAccountRepository.Update(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return updated;
        }

        [HttpGet("remove")]
        [APIKEYValidation]
        public async Task<bool> Delete(
            [FromQuery] string accountId,
            [FromQuery] string subAccountId)
        {
            bool deleted = false;
            try
            {
                deleted = await _subAccountRepository.Delete(accountId, subAccountId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return deleted;
        }



        [HttpGet("users")]
        [APIKEYValidation]
        public async Task<List<SubAccountResult>?> GetAccountAll(
            [FromQuery] string userId,
            [FromQuery] int pageNumber,
            [FromQuery] int numberPerPage)
        {
            List<SubAccountResult>? results = null;
            try
            {
                results = await _subAccountRepository.GetAccountAll(userId, pageNumber, numberPerPage);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return results;
        }

        [HttpGet("account")]
        [APIKEYValidation]
        public async Task<SubAccountResult?> GetSubAccountById([FromQuery] string subAccountId)
        {
            SubAccountResult? result = null;
            try
            {
                result = await _subAccountRepository.GetSubAccountById(subAccountId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return result;
        }



        [HttpGet("roles")]
        [APIKEYValidation]
        public async Task<List<SubAccountRoleResult>?> GetRoleAll([FromQuery] string userId)
        {
            List<SubAccountRoleResult>? results = null;
            try
            {
                results = await _subAccountRepository.GetRoleAll(userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return results;
        }


        [HttpGet("associat/accounts")]
        [APIKEYValidation]
        public async Task<List<AccountAssociatResult>?> GetAssociatUserAccount([FromQuery] string userId)
        {
            List<AccountAssociatResult>? results = null;
            try
            {
                results = await _subAccountRepository.GetAssociatUserAccount(userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return results;
        }
    }
}
