using SUNDAY.DTO.Paiement.Requests;
using SUNDAY.DTO.Paiement.Results;
using SUNDAY.DTO.Withdraw.Results;

namespace SUNDAY.REPOSITORIES.Paiements.Interfaces
{
    public interface IPaymentsRepository
    {
        //Task<PaymentResult?> ProccessPaiement(PaymentRequest request);
        Task<NoCashPaymentResult?> ProccessPaiement(PaymentRequest request);
        Task<PaymentResult?> ProccessFundPaiement(FundPaymentRequest request);
        Task<PaymentResult?> ProccessCardPaiement(PaymentRequest request);
        Task<PaymentResult?> ProccessCashPaiement(PaymentRequest request);
        Task<WithdrawResult?> ProccessWithdraw(string orderId);
        Task<bool> ConfirmPaiement(ConfirmationPaymentRequest request);
        Task<string> GetCategoryImageFirebaseStyorageUrl();
        Task UpdatePaiementStatut(string code, string name);
        Task CashPaiement(string code, string name);
    }
}
