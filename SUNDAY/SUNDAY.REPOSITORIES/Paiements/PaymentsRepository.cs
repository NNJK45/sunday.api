using FirebaseAdmin.Auth;
using Google.Cloud.Firestore;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Stripe;
using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.Account;
using SUNDAY.DAL.Models.Event;
using SUNDAY.DAL.Models.Participants;
using SUNDAY.DAL.Models.Payment;
using SUNDAY.DAL.Models.Reservation;
using SUNDAY.DAL.Models.Withdraw;
using SUNDAY.DTO.Images.Results;
using SUNDAY.DTO.Paiement.Requests;
using SUNDAY.DTO.Paiement.Results;
using SUNDAY.DTO.Withdraw.Requests;
using SUNDAY.DTO.Withdraw.Results;
using SUNDAY.REPOSITORIES.Invitations.Interfaces;
using SUNDAY.REPOSITORIES.Paiements.Interfaces;
using SUNDAY.REPOSITORIES.Transactions.Interfaces;
using SUNDAY.TOOLS.Crypto;
using SUNDAY.TOOLS.Https.Interfaces;
using SUNDAY.TOOLS.MailsSender.MailsSender.interfaces;

namespace SUNDAY.REPOSITORIES.Paiements
{
    public class PaymentsRepository : IPaymentsRepository
    {
        private readonly FireStoreDBContext _context;
        private readonly IHttpsUtilsServices _httpsUtilsService;
        private readonly ITransactionRepository _transactionsRepository;
        private readonly IInvitationRepository _invitationRepository;
        private readonly IMailsSenderService _mailsSenderService;
        private readonly IConfiguration _config;
        private readonly string _paymentServer;
        private readonly string _iKey;
        private readonly string _appKey;
        public PaymentsRepository(FireStoreDBContext context, IHttpsUtilsServices httpsUtilsService,
            ITransactionRepository transactionsRepository,
            IMailsSenderService mailsSenderService,
            IConfiguration config,
            IInvitationRepository invitationRepository)
        {
            _context = context;
            _config = config;
            StripeConfiguration.ApiKey = _config["Stripe:SecretKey"];
            _paymentServer = _config["PaymentAggregatorUrl"] ?? string.Empty;
            _iKey = _config["IKey"] ?? string.Empty;
            _appKey = _config["AppKey"] ?? string.Empty;
            _httpsUtilsService = httpsUtilsService;
            _transactionsRepository = transactionsRepository;
            _invitationRepository = invitationRepository;
            _mailsSenderService = mailsSenderService;
        }


        public async Task<bool> ConfirmPaiement(ConfirmationPaymentRequest request)
        {
            bool paid = false;

            if (request != null && request.transaction_type.ToString()!.ToLower().Trim().Equals("payin"))
                if (request.app_transaction_ref is not null && !request.app_transaction_ref.Contains("|"))
                    paid = await this.Paiement(request);
                else paid = await FundPaiement(request);
            else if (request != null && request.transaction_type.ToString()!.ToLower().Trim().Equals("payout"))
                paid = await this.Withdraw(request);
            return paid;
        }


        public async Task<NoCashPaymentResult?> ProccessPaiement(PaymentRequest request)
        {
            NoCashPaymentResult? result = default;
            List<ReservationDocument>? existingReservations =
                await _context.GetByKeywordAsync<ReservationDocument>
                ("Event Reservations", "Code", request.OrderId);

            if (existingReservations != null && existingReservations.Count > 0)
            {
                ReservationDocument? existingReservation = existingReservations.FirstOrDefault();
                if (existingReservation != null)
                {

                    NoCashPaymentRequest payer = new NoCashPaymentRequest()
                    {
                        i_space_key = _iKey,
                        app_space_key = _appKey,
                        order_id = request.OrderId,
                        amount = existingReservation.TotalAmountToPaid.ToString() ?? string.Empty,
                        //amount = "10",
                        country = "CM",
                        payment_method = request.PaiementMethod.ToUpper().Trim(),
                        payment_type = "CM_MOBILEMONEY",
                        user_data = new UserData()
                        {
                            user_phone = "237" + request.PaiementPhoneNumber
                        },
                    };





                    result = await this._httpsUtilsService.Post<NoCashPaymentRequest, NoCashPaymentResult>(
                        _paymentServer, payer, 1);


                    if (result != null)
                    {

                        bool paid = await _context.CreateAsync("Payments", new PaymentDocument()
                        {
                            Id = Guid.NewGuid().ToString(),
                            UserName = request.UserName,
                            PhoneNumber = request.PhoneNumber,
                            Email = request.Email,
                            OrderId = request.OrderId,
                            PaymentMethod = request.PaiementMethod,
                            CreditCardNumber = "",
                            PaiementPhoneNumber = request.PaiementPhoneNumber,
                            Application = "",
                            AppTransactionReference = "",
                            OperatorTransactionReference = "",
                            TransactionReference = "",
                            TransactionType = "",
                            TransactionAmount = 0,
                            TransactionFees = 0,
                            TransactionCurrency = "",
                            TransactionOperator = "",
                            TransactionStatus = result.Data.Status,
                            TransactionReason = "",
                            TransactionMessage = "",
                            CustomerPhoneNumber = "",
                            Signature = "",
                            Paid = false,
                            PaymentDate = DateTime.Now.ToUniversalTime(),
                            CreatedDate = DateTime.Now.ToUniversalTime(),
                            ModifiedDate = DateTime.Now.ToUniversalTime(),
                            Deleted = false
                        }) != null;
                    }
                }

            }

            return result;
        }


        //public async Task<PaymentResult?> ProccessPaiement(PaymentRequest request)
        //{
        //    PaymentResult? result = default;
        //    List<ReservationDocument>? existingReservations =
        //        await _context.GetByKeywordAsync<ReservationDocument>
        //        ("Event Reservations", "Code", request.OrderId);

        //    if (existingReservations != null && existingReservations.Count > 0)
        //    {
        //        ReservationDocument? existingReservation = existingReservations.FirstOrDefault();
        //        if (existingReservation != null)
        //        {

        //            PaieRequest payer = new PaieRequest()
        //            {
        //                transaction_amount = existingReservation.TotalAmountToPaid.ToString()!,
        //                //transaction_amount = "10",
        //                transaction_currency = "XAF",
        //                transaction_reason = "Places pour participer à l'évènement " + existingReservation.ReservationEvent?.Title,
        //                app_transaction_ref = request.OrderId,
        //                customer_phone_number = request.PaiementPhoneNumber,
        //                customer_name = request.UserName,
        //                customer_email = request.Email,
        //                customer_lang = "fr"
        //            };


        //            result = await this._httpsUtilsService.Post<PaieRequest, PaymentResult>(
        //                "https://my-coolpay.com/api/8aeb4299-45a7-4f48-90c9-4df9e81e67b0/payin", payer, 1);


        //            if (result != null)
        //            {

        //                bool paid = await _context.CreateAsync("Payments", new PaymentDocument()
        //                {
        //                    Id = Guid.NewGuid().ToString(),
        //                    UserName = request.UserName,
        //                    PhoneNumber = request.PhoneNumber,
        //                    Email = request.Email,
        //                    OrderId = request.OrderId,
        //                    PaymentMethod = request.PaiementMethod,
        //                    CreditCardNumber = "",
        //                    PaiementPhoneNumber = request.PaiementPhoneNumber,
        //                    Application = "",
        //                    AppTransactionReference = "",
        //                    OperatorTransactionReference = "",
        //                    TransactionReference = "",
        //                    TransactionType = "",
        //                    TransactionAmount = 0,
        //                    TransactionFees = 0,
        //                    TransactionCurrency = "",
        //                    TransactionOperator = "",
        //                    TransactionStatus = result.Status.ToLower().Trim() == "success" ? "Pending" : result.Status,
        //                    TransactionReason = "",
        //                    TransactionMessage = "",
        //                    CustomerPhoneNumber = "",
        //                    Signature = "",
        //                    Paid = false,
        //                    PaymentDate = DateTime.Now.ToUniversalTime(),
        //                    CreatedDate = DateTime.Now.ToUniversalTime(),
        //                    ModifiedDate = DateTime.Now.ToUniversalTime(),
        //                    Deleted = false
        //                }) != null;
        //            }
        //        }

        //    }

        //    return result;
        //}

        public async Task<PaymentResult?> ProccessFundPaiement(FundPaymentRequest request)
        {
            PaymentResult? result = default;
            EventDocument? eventDocument = await _context.GetByIdAsync<EventDocument>("Events", request.OrderId);
            if (eventDocument is not null)
            {
                request.OrderId = $"{request.OrderId}|{Guid.NewGuid().ToString().Replace("-", "").Substring(0, 6)}";

                PaieRequest payer = new PaieRequest()
                {
                    transaction_amount = request.Amount.ToString(),
                    //transaction_amount = "10",
                    transaction_currency = "XAF",
                    transaction_reason = "Places pour participer à l'évènement " + eventDocument?.Title,
                    app_transaction_ref = request.OrderId,
                    customer_phone_number = request.PaiementPhoneNumber,
                    customer_name = request.UserName,
                    customer_email = request.Email,
                    customer_lang = "fr"
                };


                result = await this._httpsUtilsService.Post<PaieRequest, PaymentResult>(
                    "https://my-coolpay.com/api/8aeb4299-45a7-4f48-90c9-4df9e81e67b0/payin", payer, 1);


                if (result != null)
                {

                    bool paid = await _context.CreateAsync("Fund Payments", new FundPaymentDocument()
                    {
                        Id = Guid.NewGuid().ToString(),
                        UserName = request.UserName,
                        PhoneNumber = request.PhoneNumber,
                        Email = request.Email,
                        OrderId = request.OrderId,
                        EventId = eventDocument?.Id ?? string.Empty,
                        PaymentMethod = request.PaiementMethod,
                        PaiementPhoneNumber = request.PaiementPhoneNumber,
                        TransactionType = "",
                        TransactionAmount = Int32.Parse(request.Amount.ToString()),
                        Amount = request.Amount.ToString(),
                        TransactionFees = 0,
                        TransactionCurrency = "",
                        TransactionOperator = "",
                        TransactionStatus = result.Status.ToLower().Trim() == "success" ? "Pending" : result.Status,
                        TransactionReason = "",
                        TransactionMessage = "",
                        Paid = false,
                        PaymentDate = DateTime.Now.ToUniversalTime(),
                        CreatedDate = DateTime.Now.ToUniversalTime(),
                        ModifiedDate = DateTime.Now.ToUniversalTime(),
                        Deleted = false
                    }) != null;
                }
            }

            return result;
        }

        public async Task<PaymentResult?> ProccessCardPaiement(PaymentRequest request)
        {
            PaymentResult? result = default;
            List<ReservationDocument>? existingReservations =
                await _context.GetByKeywordAsync<ReservationDocument>
                ("Event Reservations", "Code", request.OrderId);

            if (existingReservations != null && existingReservations.Count > 0)
            {
                ReservationDocument? existingReservation = existingReservations.FirstOrDefault();
                if (existingReservation != null)
                {
                    decimal usd = (decimal)(existingReservation?.ReservationPackage?.Amount / 600)!;
                    var options = new PaymentIntentCreateOptions
                    {
                        Amount = (int)Math.Round(usd * 100, MidpointRounding.AwayFromZero), // en centimes ! 1000 = 10€
                        Currency = "usd",
                        Metadata = new Dictionary<string, string>
                        {
                            { "OrderId", request.OrderId.ToString() },
                            { "UserName", request.UserName },
                            { "PhoneNumber", request.PhoneNumber },
                            { "Email", request.Email }
                        }
                    };

                    var service = new PaymentIntentService();
                    PaymentIntent? reslt = null;
                    reslt = await service.CreateAsync(options);
                    if (reslt != null)
                    {
                        bool paid = await _context.CreateAsync("Payments", new PaymentDocument()
                        {
                            Id = Guid.NewGuid().ToString(),
                            UserName = request.UserName,
                            PhoneNumber = request.PhoneNumber,
                            Email = request.Email,
                            OrderId = request.OrderId,
                            PaymentMethod = request.PaiementMethod,
                            CreditCardNumber = "",
                            PaiementPhoneNumber = request.PaiementPhoneNumber,
                            Application = "",
                            AppTransactionReference = "",
                            OperatorTransactionReference = "",
                            TransactionReference = "",
                            TransactionType = "",
                            TransactionAmount = 0,
                            TransactionFees = 0,
                            TransactionCurrency = "",
                            TransactionOperator = "",
                            TransactionStatus = reslt.Status,
                            TransactionReason = "",
                            TransactionMessage = "",
                            CustomerPhoneNumber = "",
                            Signature = "",
                            Paid = reslt.Status.ToLower().Trim() == "succeeded" ? true : false,
                            PaymentDate = DateTime.Now.ToUniversalTime(),
                            CreatedDate = DateTime.Now.ToUniversalTime(),
                            ModifiedDate = DateTime.Now.ToUniversalTime(),
                            Deleted = false
                        }) != null;

                        result = new PaymentResult()
                        {
                            Status = reslt.Status,
                            Transaction_ref = request.OrderId,
                            Ussd = reslt.ClientSecret
                        };


                    }
                }

            }

            return result;
        }

        public async Task<PaymentResult?> ProccessCashPaiement(PaymentRequest request)
        {
            PaymentResult? result = default;
            List<ReservationDocument>? existingReservations =
                await _context.GetByKeywordAsync<ReservationDocument>
                ("Event Reservations", "Code", request.OrderId);

            if (existingReservations != null && existingReservations.Count > 0)
            {
                ReservationDocument? existingReservation = existingReservations.FirstOrDefault();
                if (existingReservation != null)
                {
                    bool paid = await _context.CreateAsync("Payments", new PaymentDocument()
                    {
                        Id = Guid.NewGuid().ToString(),
                        UserName = request.UserName,
                        PhoneNumber = request.PhoneNumber,
                        Email = request.Email,
                        OrderId = request.OrderId,
                        PaymentMethod = request.PaiementMethod,
                        CreditCardNumber = "",
                        PaiementPhoneNumber = "",
                        Application = "",
                        AppTransactionReference = "",
                        OperatorTransactionReference = "",
                        TransactionReference = "",
                        TransactionType = "",
                        TransactionAmount = 0,
                        TransactionFees = 0,
                        TransactionCurrency = "",
                        TransactionOperator = "",
                        TransactionStatus = "Pending",
                        TransactionReason = "",
                        TransactionMessage = "",
                        CustomerPhoneNumber = "",
                        Signature = "",
                        Paid = false,
                        PaymentDate = DateTime.Now.ToUniversalTime(),
                        CreatedDate = DateTime.Now.ToUniversalTime(),
                        ModifiedDate = DateTime.Now.ToUniversalTime(),
                        Deleted = false
                    }) != null;
                    result = new PaymentResult()
                    {
                        Status = "Success",
                        Transaction_ref = request.OrderId,
                        Ussd = ""
                    };
                    BackgroundJob.Enqueue(() => _invitationRepository.SendUserReservationCode(request.OrderId));
                }

            }

            return result;
        }

        public async Task<WithdrawResult?> ProccessWithdraw(string orderId)
        {

            WithdrawResult? result = default;
            string code = orderId.Decrypt();
            List<WithdrawDocument>? existingWithdraws = await _context.GetByKeywordAsync<WithdrawDocument>("Withdraws", "OrderId", code);
            if (existingWithdraws != null && existingWithdraws.Count > 0)
            {
                WithdrawDocument? request = existingWithdraws.FirstOrDefault();

                if (request != null && request.TransactionAmount > 50)
                {
                    UserRecord? user = null;
                    user = await FirebaseAuth.DefaultInstance.GetUserByEmailAsync(request!.Email);
                    if (user == null)
                    {
                        user = await FirebaseAuth.DefaultInstance.GetUserByPhoneNumberAsync(request!.WithdrawPhoneNumber);
                    }
                    List<AccountDocument>? userExistingAccounts = await _context.GetByKeywordAsync<AccountDocument>("Accounts", "UserId", user.Uid);
                    if (userExistingAccounts != null && userExistingAccounts!.Count > 0)
                    {
                        AccountDocument existingAccount = userExistingAccounts.FirstOrDefault()!;


                        if (request.TransactionAmount.CompareTo(existingAccount.Amount) < 0)
                        {

                            DrawRequest payer = new DrawRequest()
                            {
                                transaction_amount = request.TransactionAmount.ToString()!,
                                transaction_currency = "XAF",
                                transaction_reason = "Retrait des fonds de la plateforme SUNDAY  ",
                                transaction_operator = request.PaymentMethod.ToLower().Trim().Equals("om") ? "CM_OM" : "CM_MOMO",
                                app_transaction_ref = request.OrderId,
                                customer_phone_number = request.WithdrawPhoneNumber,
                                customer_name = request.UserName,
                                customer_email = request.Email,
                                customer_lang = "fr"
                            };

                            result = await this._httpsUtilsService.Post<DrawRequest, WithdrawResult>(
                                "https://my-coolpay.com/api/8aeb4299-45a7-4f48-90c9-4df9e81e67b0/payout", payer, 0);


                        }
                        else if (request.TransactionAmount.CompareTo(existingAccount.Amount) >= 0)
                        {
                            result = new WithdrawResult()
                            {
                                Status = "Echec",
                                Message = "Solde de votre compte est insuffisant",
                                Transaction_ref = request.OrderId
                            };
                        }
                    }
                }
                else
                {
                    result = new WithdrawResult()
                    {
                        Status = "Echec",
                        Message = "Le montant à retire doit etre superieur à 50XAF",
                        Transaction_ref = request?.OrderId!
                    };
                }

            }

            return result;
        }

        private async Task<bool> Paiement(ConfirmationPaymentRequest request)
        {
            bool paid = false;
            List<PaymentDocument>? existingPayments = await _context.GetByKeywordAsync<PaymentDocument>("Payments", "OrderId", request.app_transaction_ref);
            if (existingPayments != null && existingPayments.Count > 0)
            {
                PaymentDocument? existingPayment = existingPayments.FirstOrDefault();
                if (existingPayment != null)
                {
                    Dictionary<FieldPath, object> updatedFields = new Dictionary<FieldPath, object>()
                    {
                        { new FieldPath("Application"), request.application },
                        { new FieldPath("AppTransactionReference"), request.app_transaction_ref },
                        { new FieldPath("OperatorTransactionReference"), request.operator_transaction_ref },
                        { new FieldPath("TransactionReference"), request.transaction_ref },
                        { new FieldPath("TransactionType"), request.transaction_type },

                        { new FieldPath("TransactionAmount"), request.transaction_amount },
                        { new FieldPath("TransactionFees"), request.transaction_fees },
                        { new FieldPath("TransactionCurrency"), request.transaction_currency },
                        { new FieldPath("TransactionOperator"), request.transaction_operator },

                        { new FieldPath("TransactionStatus"), request.transaction_status },
                        { new FieldPath("TransactionReason"), request.transaction_reason },
                        { new FieldPath("TransactionMessage"), request.transaction_message },
                        { new FieldPath("CustomerPhoneNumber"),request.customer_phone_number},
                        { new FieldPath("Signature"), request.signature },
                        { new FieldPath("Paid"), request.transaction_status.ToLower().Trim() == "success" ? true : false},
                        { new FieldPath("ModifiedDate"), DateTime.Now.ToUniversalTime() }
                    };
                    paid = await _context.UpdateFieldsAsync<PaymentDocument>("Payments", existingPayment.Id, updatedFields) != null;

                    if (request.transaction_status.ToLower().Trim() == "success" && request.transaction_status.ToLower().Trim() != "failed")
                    {

                        List<ReservationDocument>? existingReservations = await _context.
                            GetByKeywordAsync<ReservationDocument>("Event Reservations", "Code", request.app_transaction_ref);

                        if (existingReservations != null && existingReservations.Count() > 0)
                        {
                            bool isPaid = await _context.UpdateFieldsAsync<ReservationDocument>("Event Reservations", existingReservations.FirstOrDefault()?.Id!,
                            new Dictionary<FieldPath, object>()
                            {
                                { new FieldPath("Paid"), request.transaction_status.ToLower().Trim() == "success" ? true : false}
                            }) != null;


                            foreach (var item in existingReservations.FirstOrDefault()?.ReservationParticipants!)
                            {
                                await _context.UpdateFieldsAsync<ParticipantDocument>("Event Participants", item.Id!,
                                new Dictionary<FieldPath, object>()
                                {
                                { new FieldPath("Paid"), request.transaction_status.ToLower().Trim() == "success" ? true : false}
                                });
                            }
                        }

                        if (request.transaction_reason.ToLower().Trim() != "timeout")
                        {
                            string? eventId = existingReservations?.FirstOrDefault()?.ReservationEvent?.Id;
                            EventDocument? document = await _context.GetByIdAsync<EventDocument>("Events", eventId!);
                            Dictionary<FieldPath, object> updatedEvent = new Dictionary<FieldPath, object>()
                        {
                            {
                                new FieldPath("TotalParticipants"),
                                (document?.TotalParticipants ?? 0) +
                                (existingReservations?.FirstOrDefault()?.TotalParticipants ?? 0)
                            },
                            {
                                new FieldPath("AvaillablePlace"),
                                (
                                    (document?.AvaillablePlace != null && document.AvaillablePlace != 0)
                                        ? document.AvaillablePlace
                                        : document?.TotalParticipants ?? 0
                                ) -
                                (existingReservations?.FirstOrDefault()?.TotalParticipants ?? 0)
                            },
                            {
                                new FieldPath("ModifiedDate"),
                                DateTime.UtcNow.ToUniversalTime()
                            }
                        };
                            await _context.UpdateFieldsAsync<EventDocument>("Events", existingReservations?.FirstOrDefault()?.ReservationEvent?.Id!, updatedEvent);


                            // create transaction into user account
                            bool created = await _transactionsRepository.Create(request.app_transaction_ref,
                                existingReservations!.FirstOrDefault()!.EventManager!,
                                request.transaction_operator, "Paiement", 0);

                            // edit user account
                            // bool edited = await _accountsRepository.Edit(existingReservations!.FirstOrDefault()!.EventManager!, request.transaction_amount, 0);

                            //envois des invitations.
                            await _invitationRepository.SendUserInvitation(request.app_transaction_ref);

                        }

                    }
                }
            }
            return paid;
        }

        private async Task<bool> FundPaiement(ConfirmationPaymentRequest request)
        {
            bool paid = false;
            List<FundPaymentDocument>? existingPayments = await _context.GetByKeywordAsync<FundPaymentDocument>("Fund Payments", "OrderId", request.app_transaction_ref);
            if (existingPayments != null && existingPayments.Count > 0)
            {
                FundPaymentDocument? existingPayment = existingPayments.FirstOrDefault();
                if (existingPayment != null)
                {
                    Dictionary<FieldPath, object> updatedFields = new Dictionary<FieldPath, object>()
                    {

                        { new FieldPath("TransactionType"), request.transaction_type },
                        { new FieldPath("TransactionAmount"), request.transaction_amount },
                        { new FieldPath("TransactionFees"), request.transaction_fees },
                        { new FieldPath("TransactionCurrency"), request.transaction_currency },
                        { new FieldPath("TransactionOperator"), request.transaction_operator },

                        { new FieldPath("TransactionStatus"), request.transaction_status },
                        { new FieldPath("TransactionReason"), request.transaction_reason },
                        { new FieldPath("TransactionMessage"), request.transaction_message },
                        { new FieldPath("Paid"), request.transaction_status.ToLower().Trim() == "success" ? true : false},
                        { new FieldPath("ModifiedDate"), DateTime.Now.ToUniversalTime() }
                    };
                    paid = await _context.UpdateFieldsAsync<FundPaymentDocument>("Fund Payments", existingPayment.Id, updatedFields) != null;

                    if (request.transaction_status.ToLower().Trim() == "success")
                    {
                        EventDocument? eventDocument = await _context.GetByIdAsync<EventDocument>("Events", existingPayment!.OrderId.Split("|")[0]);
                        string userId = eventDocument?.UserId ?? string.Empty;
                        UserRecord user = await FirebaseAuth.DefaultInstance.GetUserAsync(userId);

                        await _mailsSenderService.SendOrganizerFundingEmailTemplate(
                            "fr",
                            user.DisplayName,
                            eventDocument?.Title ?? "",
                            existingPayment.UserName ?? "Anonyme",
                            existingPayment.Amount.ToString(),
                            existingPayment.CreatedDate.ToString("dd MMM yyyy", new System.Globalization.CultureInfo("fr-FR")),
                            eventDocument?.EventStartDate!, eventDocument?.EventStartHour!, eventDocument?.EventEndDate!,
                            eventDocument?.EventEndHour!,
                            eventDocument?.Address!, eventDocument?.EventCoverThumbnail!, user.Email
                        );

                        if (!string.IsNullOrEmpty(existingPayment.Email))
                            await _mailsSenderService.SendUserFundingEmailTemplate(
                            "fr",
                            existingPayment.UserName ?? "Anonyme",
                            eventDocument?.Title ?? "",
                            eventDocument?.EventStartDate!, eventDocument?.EventStartHour!, eventDocument?.EventEndDate!,
                            eventDocument?.EventEndHour!,
                            eventDocument?.Address!, eventDocument?.EventCoverThumbnail!, existingPayment.Email
                        );

                    }
                }
            }
            return paid;
        }

        private async Task<bool> Withdraw(ConfirmationPaymentRequest request)
        {
            bool paid = false;
            List<WithdrawDocument>? existingWithdraws = await _context.GetByKeywordAsync<WithdrawDocument>("Withdraws", "OrderId", request.app_transaction_ref);
            if (existingWithdraws != null && existingWithdraws.Count > 0)
            {
                WithdrawDocument? existingWithdraw = existingWithdraws.FirstOrDefault();
                if (existingWithdraw != null)
                {
                    Dictionary<FieldPath, object> updatedFields = new Dictionary<FieldPath, object>()
                    {
                        { new FieldPath("Application"), request.application },
                        { new FieldPath("AppTransactionReference"), request.app_transaction_ref },
                        { new FieldPath("OperatorTransactionReference"), request.operator_transaction_ref },
                        { new FieldPath("TransactionReference"), request.transaction_ref },
                        { new FieldPath("TransactionType"), request.transaction_type },

                        { new FieldPath("Amount"), request.transaction_amount },
                        { new FieldPath("TransactionAmount"), request.transaction_amount },
                        { new FieldPath("TransactionFees"), request.transaction_fees },
                        { new FieldPath("TransactionCurrency"), request.transaction_currency },
                        { new FieldPath("TransactionOperator"), request.transaction_operator },

                        { new FieldPath("TransactionStatus"), request.transaction_status },
                        { new FieldPath("TransactionReason"), request.transaction_reason },
                        { new FieldPath("TransactionMessage"), request.transaction_message },
                        { new FieldPath("CustomerPhoneNumber"),request.customer_phone_number},
                        { new FieldPath("Signature"), request.signature },
                        { new FieldPath("Withdraw"), request.transaction_status.ToLower().Trim() == "success" ? true : false},
                        { new FieldPath("ModifiedDate"), DateTime.Now.ToUniversalTime() }
                    };
                    paid = await _context.UpdateFieldsAsync<PaymentDocument>("Withdraws", existingWithdraw.Id, updatedFields) != null;

                    if (request.transaction_status.ToLower().Trim() == "success")
                    {
                        UserRecord user = await FirebaseAuth.DefaultInstance.GetUserByEmailAsync(existingWithdraw!.Email);
                        // create transaction into user account
                        bool created = await _transactionsRepository.Create(request.app_transaction_ref,
                            user.Uid, request.transaction_operator.Split("_")[1], "Retrait", request.transaction_amount);

                        // edit user account
                        //bool edited = await _accountsRepository.Edit(user.Uid, request.transaction_amount, 1);

                    }
                }
            }
            return paid;
        }

        public async Task<string> GetCategoryImageFirebaseStyorageUrl()
        {
            string url = "";
            FirebaseStorageImageResult? result = await this._httpsUtilsService.GetBySingle<FirebaseStorageImageResult>("https://firebasestorage.googleapis.com/v0/b/sunday-80a20.appspot.com/o/049e8e.png");
            if (result != null)
                url = "https://firebasestorage.googleapis.com/v0/b/sunday-80a20.appspot.com/o/049e8e.png?alt=media&token=" + result.downloadTokens;

            return url;
        }



        public async Task UpdatePaiementStatut(string code, string transactionName)
        {
            List<ReservationDocument>? existingReservations =
                await _context.GetByKeywordAsync<ReservationDocument>
                ("Event Reservations", "Code", code);
            if (existingReservations != null && existingReservations?.Count > 0)
            {
                ReservationDocument? existingReservation = existingReservations.FirstOrDefault();
                if (existingReservation != null)
                {
                    bool isPaid = await _context.UpdateFieldsAsync<ReservationDocument>("Event Reservations", existingReservation.Id!,
                                           new Dictionary<FieldPath, object>()
                                           {
                                { new FieldPath("Paid"), true}
                                           }) != null;


                    foreach (var item in existingReservation.ReservationParticipants!)
                    {
                        await _context.UpdateFieldsAsync<ParticipantDocument>("Event Participants", item.Id!,
                        new Dictionary<FieldPath, object>()
                        {
                                { new FieldPath("Paid"), true}
                        });
                    }


                    EventDocument? document = await _context.GetByIdAsync<EventDocument>("Events", existingReservation?.ReservationEvent?.Id!);
                    Dictionary<FieldPath, object> updatedEvent = new Dictionary<FieldPath, object>()
                        {
                             {
                                new FieldPath("TotalParticipants"),
                                (document?.TotalParticipants ?? 0) +
                                (existingReservations?.FirstOrDefault()?.TotalParticipants ?? 0)
                            },
                            {
                                new FieldPath("AvaillablePlace"),
                                (
                                    (document?.AvaillablePlace != null && document.AvaillablePlace != 0)
                                        ? document.AvaillablePlace
                                        : document?.TotalParticipants ?? 0
                                ) -
                                (existingReservations?.FirstOrDefault()?.TotalParticipants ?? 0)
                            },
                            {
                                new FieldPath("ModifiedDate"),
                                DateTime.UtcNow.ToUniversalTime()
                            }
                        };
                    await _context.UpdateFieldsAsync<EventDocument>("Events", document?.Id!, updatedEvent);

                    // create transaction into user account
                    bool created = await _transactionsRepository.Create(code,
                        existingReservations!.FirstOrDefault()!.EventManager!, transactionName, "Paiement", 0);

                    await _invitationRepository.SendUserInvitation(code!);
                }

            }

        }


        public async Task CashPaiement(string code, string name)
        {
            List<ReservationDocument>? existingReservations =
                await _context.GetByKeywordAsync<ReservationDocument>
                ("Event Reservations", "Code", code);
            if (existingReservations != null && existingReservations?.Count > 0)
            {
                ReservationDocument? existingReservation = existingReservations.FirstOrDefault();
                if (existingReservation != null)
                {
                    bool isPaid = await _context.UpdateFieldsAsync<ReservationDocument>("Event Reservations", existingReservation.Id!,
                        new Dictionary<FieldPath, object>()
                        {
                            { new FieldPath("Paid"), true}
                        }) != null;

                    var item = existingReservation.ReservationParticipants?
                        .Where(p => p.Name?.ToLower().Trim() == name.ToLower().Trim()).FirstOrDefault();
                    await _context.UpdateFieldsAsync<ParticipantDocument>("Event Participants", item?.Id!,
                        new Dictionary<FieldPath, object>()
                        {
                                { new FieldPath("Paid"), true}
                        });


                    EventDocument? document = await _context.GetByIdAsync<EventDocument>("Events", existingReservation?.ReservationEvent?.Id!);
                    Dictionary<FieldPath, object> updatedEvent = new Dictionary<FieldPath, object>()
                        {
                             {
                                new FieldPath("TotalParticipants"),
                                (document?.TotalParticipants ?? 0) +
                                (existingReservations?.FirstOrDefault()?.TotalParticipants ?? 0)
                            },
                            {
                                new FieldPath("AvaillablePlace"),
                                (
                                    (document?.AvaillablePlace != null && document.AvaillablePlace != 0)
                                        ? document.AvaillablePlace
                                        : document?.TotalParticipants ?? 0
                                ) -
                                (existingReservations?.FirstOrDefault()?.TotalParticipants ?? 0)
                            },
                            {
                                new FieldPath("ModifiedDate"),
                                DateTime.UtcNow.ToUniversalTime()
                            }
                        };
                    await _context.UpdateFieldsAsync<EventDocument>("Events", document?.Id!, updatedEvent);

                    // create transaction into user account
                    bool created = await _transactionsRepository.CreateCashTransaction(code,
                        existingReservations!.FirstOrDefault()!.EventManager!, name, "Paiement", 0);

                    await _invitationRepository.SendUserInvitation(code!, name);
                }

            }

        }
    }
}
