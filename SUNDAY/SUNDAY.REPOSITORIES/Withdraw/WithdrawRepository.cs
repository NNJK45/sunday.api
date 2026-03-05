using Hangfire;
using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.Withdraw;
using SUNDAY.DTO.Withdraw.Requests;
using SUNDAY.REPOSITORIES.Withdraw.Interfaces;
using SUNDAY.TOOLS.MailsSender.MailsSender.interfaces;

namespace SUNDAY.REPOSITORIES.Withdraw
{
    public class WithdrawRepository : IWithdrawRepository
    {
        private readonly FireStoreDBContext _context;
        private readonly IMailsSenderService _mailsSenderService;
        public WithdrawRepository(FireStoreDBContext context,
            IMailsSenderService mailsSenderService)
        {
            _context = context;
            _mailsSenderService = mailsSenderService;
        }

        public async Task<bool> InitiateWithdrawAsync(WithdrawRequest request)
        {
            bool created = await _context.CreateAsync("Withdraws", new WithdrawDocument()
            {
                Id = Guid.NewGuid().ToString(),
                UserName = request.UserName,
                PhoneNumber = request.PhoneNumber,
                Email = request.Email,
                OrderId = request.OrderId,
                PaymentMethod = request.WithdrawMethod,
                CreditCardNumber = "",
                WithdrawPhoneNumber = request.WithdrawPhoneNumber,
                Application = "",
                AppTransactionReference = "",
                OperatorTransactionReference = "",
                TransactionReference = "",
                TransactionType = "",
                TransactionAmount = request.AmountToWithdraw,
                TransactionFees = 0,
                TransactionCurrency = "",
                TransactionOperator = "",
                TransactionStatus = "Pending",
                TransactionReason = "",
                TransactionMessage = "",
                CustomerPhoneNumber = "",
                Signature = "",
                Withdraw = false,
                WithdrawDate = DateTime.Now.ToUniversalTime(),
                CreatedDate = DateTime.Now.ToUniversalTime(),
                ModifiedDate = DateTime.Now.ToUniversalTime(),
                Deleted = false
            }) != null;

            BackgroundJob.Enqueue(() => _mailsSenderService.SendWithdrawsMailMessage("french", request.UserName, request.Email, request.OrderId));

            return created;
        }


    }
}
