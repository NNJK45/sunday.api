using Hangfire;
using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.Paiement.Requests;
using SUNDAY.DTO.Paiement.Results;
using SUNDAY.DTO.Withdraw.Results;
using SUNDAY.REPOSITORIES.Paiements.Interfaces;
using SUNDAY.SECURITY.Validation;

namespace SUNDAY.API.Controllers
{
    [Route("api/payments")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentsRepository _paymentsRepository;
        public PaymentsController(IPaymentsRepository paymentsRepository)
        {
            _paymentsRepository = paymentsRepository;
        }

        [HttpPost("confirm")]
        //[APIKEYValidation]
        public async Task<bool> ConfirmPaiement([FromBody] ConfirmationPaymentRequest request)
        {
            bool paid = false;
            try
            {
                paid = await _paymentsRepository.ConfirmPaiement(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return paid;
        }

        [HttpPost("proccess/payment")]
        [APIKEYValidation]
        public async Task<NoCashPaymentResult?> ProccessPaiement(PaymentRequest request)
        {
            NoCashPaymentResult? result = default;
            try
            {
                result = await _paymentsRepository.ProccessPaiement(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return result;
        }

        [HttpPost("proccess/fundpayment")]
        [APIKEYValidation]
        public async Task<PaymentResult?> ProccessFundPaiement(FundPaymentRequest request)
        {
            PaymentResult? result = default;
            try
            {
                result = await _paymentsRepository.ProccessFundPaiement(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return result;
        }

        [HttpPost("proccess/card/payment")]
        [APIKEYValidation]
        public async Task<PaymentResult?> ProccessCardPaiement([FromBody] PaymentRequest request)
        {
            PaymentResult? result = default;
            try
            {
                result = await _paymentsRepository.ProccessCardPaiement(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return result;
        }

        [HttpPost("proccess/cash/payment")]
        [APIKEYValidation]
        public async Task<PaymentResult?> ProccessCashPaiement([FromBody] PaymentRequest request)
        {
            PaymentResult? result = default;
            try
            {
                result = await _paymentsRepository.ProccessCashPaiement(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return result;
        }

        [HttpGet("update/paiement/statut")]
        [APIKEYValidation]
        public async Task<bool> UpdatePaiementStatut([FromQuery] string code, [FromQuery] string method)
        {
            try
            {
                BackgroundJob.Enqueue(() => _paymentsRepository.UpdatePaiementStatut(code, method));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return await Task.FromResult(true);
        }

        [HttpPost("cash/paiement")]
        [APIKEYValidation]
        public async Task<bool> CashPaiement([FromBody] CashRequest request)
        {
            try
            {
                BackgroundJob.Enqueue(() => _paymentsRepository.CashPaiement(request.Code, request.Name));
                //await _paymentsRepository.CashPaiement(request.Code, request.Name);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return await Task.FromResult(true);
        }

        [HttpGet("proccess/withdraws")]
        [APIKEYValidation]
        public async Task<WithdrawResult?> ProccessWithdraws([FromQuery] string orderId)
        {
            WithdrawResult? result = default;
            try
            {
                result = await _paymentsRepository.ProccessWithdraw(orderId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return result;
        }

        [HttpPost("url")]
        public async Task<string> GetCategoryImageFirebaseStyorageUrl()
        {
            string url = await _paymentsRepository.GetCategoryImageFirebaseStyorageUrl();

            return url;
        }

        [HttpGet("update/paiement/statut/manually")]
        public async Task<bool> UpdatePaiementStatut()
        {
            bool updated = false;
            try
            {
                List<string> codes = new List<string>
                {
                    "6a559",
                    "5a3c2",
                    "48a01",
                    "a86f4",
                    "cda80",
                    "33008",
                    "4fc04",
                    "2bbfe",
                    "42e0d",
                    "63e6d",
                    "94981"
                };
                foreach (string code in codes)
                {
                    BackgroundJob.Enqueue(() => _paymentsRepository.UpdatePaiementStatut(code, "ORANGE_MONEY"));
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return updated;
        }
    }
}
