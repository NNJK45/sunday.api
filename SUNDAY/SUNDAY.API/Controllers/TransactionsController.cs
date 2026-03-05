using Microsoft.AspNetCore.Mvc;
using SUNDAY.DAL.Models.Transaction;
using SUNDAY.REPOSITORIES.Transactions.Interfaces;
using SUNDAY.SECURITY.Validation;

namespace SUNDAY.API.Controllers
{
    [Route("api/transactions")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionRepository _transactionsRepository;
        public TransactionsController(ITransactionRepository transactionsRepository)
        {
            _transactionsRepository = transactionsRepository;
        }

        [HttpGet("user")]
        //[APIKEYValidation]
        public async Task<List<TransactionResult>?> GetAllUserTransactions(string userId, int pageNumber, int numberPerPage)
        {
            List<TransactionResult>? results = default;
            try
            {
                results = await _transactionsRepository.GetAllUserTransactions(userId, pageNumber, numberPerPage);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return results;
        }

        [HttpGet("create")]
        [APIKEYValidation]
        public async Task<bool> Create(string code, string userId, string name, string action, double amount)
        {
            bool results = default;
            try
            {
                results = await _transactionsRepository.Create(code, userId, name, action, amount);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return results;
        }

    }
}
