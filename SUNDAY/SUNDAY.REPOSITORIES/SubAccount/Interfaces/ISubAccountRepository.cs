using SUNDAY.DTO.SubAccount.Requests;
using SUNDAY.DTO.SubAccount.Results;

namespace SUNDAY.REPOSITORIES.SubAccount.Interfaces
{
    public interface ISubAccountRepository
    {
        Task<EditSubAccountResult?> Create(EditSubAccountRequest request);
        Task<bool> Update(EditSubAccountRequest request);
        Task<List<SubAccountResult>?> GetAccountAll(string userId, int pageNumber, int numberPerPage);
        Task<List<SubAccountRoleResult>> GetRoleAll(string userId);
        Task<SubAccountResult> GetSubAccountById(string subAccountId);
        Task<bool> Delete(string AccountId, string subAccountId);
        Task<List<AccountAssociatResult>?> GetAssociatUserAccount(string userId);



    }
}
