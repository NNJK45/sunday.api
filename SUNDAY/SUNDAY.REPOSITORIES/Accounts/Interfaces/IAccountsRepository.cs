using SUNDAY.DTO.Account.Results;

namespace SUNDAY.REPOSITORIES.Accounts.Interfaces
{
    public interface IAccountsRepository
    {
        Task<bool> Edit(string userId, double amount, int transaction, bool isCash);
        Task<AccountResult?> GetUserAccount(string userId);
    }
}
