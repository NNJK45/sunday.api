using SUNDAY.DAL.Models.Transaction;

namespace SUNDAY.REPOSITORIES.Transactions.Interfaces
{
    public interface ITransactionRepository
    {
        Task<bool> Create(string code, string userId, string name, string action, double amount);
        Task<bool> CreateCashTransaction(string code, string userId, string name, string action, double amount);
        Task<List<TransactionResult>> GetAllUserTransactions(string userId, int pageNumber, int numberPerPage);
    }
}
