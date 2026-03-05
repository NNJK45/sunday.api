using Google.Cloud.Firestore;
using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.Account;
using SUNDAY.DAL.Models.Manager;
using SUNDAY.DAL.Models.Reservation;
using SUNDAY.DTO.Account.Results;
using SUNDAY.REPOSITORIES.Accounts.Interfaces;

namespace SUNDAY.REPOSITORIES.Accounts
{
    public class AccountsRepository : IAccountsRepository
    {

        private readonly FireStoreDBContext _context;
        public AccountsRepository(FireStoreDBContext context)
        {
            _context = context;
        }

        public async Task<bool> Edit(string userId, double amount, int transaction, bool isCash = false)
        {
            bool edited = false;
            if (isCash)
            {
                List<CashAccountDocument>? caccounts = await _context.GetByKeywordAsync<CashAccountDocument>("Cash Accounts", "UserId", userId);
                edited = await UpdateCashAccountAsync(userId, amount, transaction, caccounts);
                if (transaction == 0)
                {
                    List<SundayCashAccountDocument>? sCaccounts = await _context.GetByKeywordAsync<SundayCashAccountDocument>("Sunday Cash Accounts", "UserId", userId);
                    await UpdateSundayCashAccountAsync(userId, amount * 8 / 100, sCaccounts);
                }

            }
            else
            {
                List<AccountDocument>? accounts = await _context.GetByKeywordAsync<AccountDocument>("Accounts", "UserId", userId);
                edited = await UpdateAccountAsync(userId, amount, transaction, accounts);

            }

            return edited;
        }

        public async Task<AccountResult?> GetUserAccount(string userId)
        {
            AccountResult? result = default;
            ManagerDocument? existingManager = await _context.GetByIdAsync<ManagerDocument>("Managers", userId);
            if (existingManager != null)
            {
                List<ReservationDocument>? existingReservation = await
                    _context.GetByKeywordAsync<ReservationDocument>("Event Reservations", "EventManager", userId);

                List<AccountDocument>? existingAccounts = await _context.
                    GetByKeywordAsync<AccountDocument>("Accounts", "UserId", userId);
                double amount = existingAccounts is not null && existingAccounts.Any() &&
                    existingAccounts.FirstOrDefault() is not null ? existingAccounts.FirstOrDefault()!.Amount : 0;

                List<CashAccountDocument>? existingCashAccounts = await _context.
                    GetByKeywordAsync<CashAccountDocument>("Cash Accounts", "UserId", userId);
                double camount = existingCashAccounts is not null && existingCashAccounts.Any() &&
                    existingCashAccounts.FirstOrDefault() is not null ? existingCashAccounts.FirstOrDefault()!.Amount : 0;

                List<SundayCashAccountDocument>? existingSundayCashAccounts = await _context.
                    GetByKeywordAsync<SundayCashAccountDocument>("Sunday Cash Accounts", "UserId", userId);
                double sCamount = existingSundayCashAccounts is not null && existingSundayCashAccounts.Any() &&
                    existingSundayCashAccounts.FirstOrDefault() is not null ? existingSundayCashAccounts.FirstOrDefault()!.Amount : 0;

                result = new AccountResult()
                {

                    Amount = amount,
                    CashAmount = camount,
                    SundayDebtAmount = sCamount,
                    TotalEvents = existingReservation!.Where(r => r.Paid == true).Count(),
                    IsCompany = existingManager?.CompagnyName != null && existingManager?.CompagnyName.Length > 0 ? true : false,
                };
            }
            return result;
        }

        private async Task<bool> UpdateAccountAsync(string userId, double amount,
            int transaction, List<AccountDocument>? accounts)
        {
            bool edited = false;
            AccountDocument? account = accounts is not null && accounts.Any() ? accounts.FirstOrDefault() : null;
            if (account is not null)
            {
                edited = await _context.
                   UpdateFieldsAsync<AccountDocument>("Accounts", account.Id,
                   new Dictionary<FieldPath, object>()
                   {
                        { new FieldPath("Amount"), transaction == 0 ?  account.Amount + amount : account.Amount - amount },
                        { new FieldPath("LastAmount"), account.Amount },
                        { new FieldPath("TransactionAmount"), Math.Abs(amount) },
                        { new FieldPath("Description"), transaction == 0 ? "Paiement effectué sur votre compte utilisateur"
                        : "Retrait effectué sur votre compte utilisateur" },
                        { new FieldPath("ModifiedDate"), DateTime.UtcNow.ToUniversalTime() }
                   }) != null;
            }
            else
            {
                edited = await _context.CreateAsync("Accounts", new AccountDocument()
                {
                    Id = Guid.NewGuid().ToString(),
                    UserId = userId,
                    Amount = amount,
                    LastAmount = amount,
                    TransactionAmount = amount,
                    Description = "Paiement effectué sur votre compte utilisateur",
                    CreatedDate = DateTime.Now.ToUniversalTime(),
                    ModifiedDate = DateTime.Now.ToUniversalTime(),
                    Deleted = false
                }) != null;
            }
            return edited;
        }

        private async Task<bool> UpdateCashAccountAsync(string userId, double amount,
            int transaction, List<CashAccountDocument>? accounts)
        {
            bool edited = false;
            CashAccountDocument? account = accounts is not null && accounts.Any() ? accounts.FirstOrDefault() : null;
            if (account is not null)
            {
                ManagerDocument? existingManager = await _context.GetByIdAsync<ManagerDocument>("Managers", userId);
                edited = await _context.
                   UpdateFieldsAsync<CashAccountDocument>("Cash Accounts", account.Id,
                   new Dictionary<FieldPath, object>()
                   {
                        { new FieldPath("Amount"), transaction == 0 ?  account.Amount + amount : account.Amount - amount },
                        { new FieldPath("LastAmount"), account.Amount },
                        { new FieldPath("TransactionAmount"), Math.Abs(amount) },
                        { new FieldPath("Description"), transaction == 0 ? "Paiement en cash effectué sur votre compte utilisateur"
                        : "Retrait en cash effectué sur votre compte utilisateur" },
                        { new FieldPath("ModifiedDate"), DateTime.UtcNow.ToUniversalTime() }
                   }) != null;
            }
            else
            {
                edited = await _context.CreateAsync("Cash Accounts", new CashAccountDocument()
                {
                    Id = Guid.NewGuid().ToString(),
                    UserId = userId,
                    Amount = amount,
                    LastAmount = amount,
                    TransactionAmount = amount,
                    Description = "Paiement en cash effectué sur votre compte utilisateur",
                    CreatedDate = DateTime.Now.ToUniversalTime(),
                    ModifiedDate = DateTime.Now.ToUniversalTime(),
                    Deleted = false
                }) != null;
            }
            return edited;
        }


        private async Task<bool> UpdateSundayCashAccountAsync(string userId, double amount,
            List<SundayCashAccountDocument>? accounts)
        {
            bool edited = false;
            SundayCashAccountDocument? account = accounts is not null && accounts.Any() ? accounts.FirstOrDefault() : null;
            ManagerDocument? existingManager = await _context.GetByIdAsync<ManagerDocument>("Managers", userId);
            if (account is not null)
            {

                edited = await _context.
                   UpdateFieldsAsync<SundayCashAccountDocument>("Sunday Cash Accounts", account.Id,
                   new Dictionary<FieldPath, object>()
                   {
                        { new FieldPath("Amount"), account.Amount + amount },
                        { new FieldPath("LastAmount"), account.Amount },
                        { new FieldPath("TransactionAmount"), Math.Abs(amount) },
                        { new FieldPath("Description"), $"Paiement en cash effectué sur le compte utilisateur {existingManager?.FullName ?? existingManager?.CompagnyName}" },
                        { new FieldPath("ModifiedDate"), DateTime.UtcNow.ToUniversalTime() }
                   }) != null;
            }
            else
            {
                edited = await _context.CreateAsync("Sunday Cash Accounts", new SundayCashAccountDocument()
                {
                    Id = Guid.NewGuid().ToString(),
                    UserId = userId,
                    Amount = amount,
                    LastAmount = amount,
                    TransactionAmount = amount,
                    Description = $"Paiement en cash effectué sur le compte utilisateur {existingManager?.FullName ?? existingManager?.CompagnyName}",
                    CreatedDate = DateTime.Now.ToUniversalTime(),
                    ModifiedDate = DateTime.Now.ToUniversalTime(),
                    Deleted = false
                }) != null;
            }
            return edited;
        }
    }
}
