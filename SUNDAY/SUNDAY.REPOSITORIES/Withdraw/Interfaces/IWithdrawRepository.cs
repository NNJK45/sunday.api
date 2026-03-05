using SUNDAY.DTO.Withdraw.Requests;

namespace SUNDAY.REPOSITORIES.Withdraw.Interfaces
{
    public interface IWithdrawRepository
    {
        public Task<bool> InitiateWithdrawAsync(WithdrawRequest request);
    }
}
