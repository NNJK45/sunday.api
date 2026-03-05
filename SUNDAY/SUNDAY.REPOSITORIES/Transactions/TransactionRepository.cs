using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.Reservation;
using SUNDAY.DAL.Models.Transaction;
using SUNDAY.REPOSITORIES.Accounts.Interfaces;
using SUNDAY.REPOSITORIES.Transactions.Interfaces;

namespace SUNDAY.REPOSITORIES.Transactions
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly FireStoreDBContext _context;
        private readonly IAccountsRepository _accountsRepository;
        public TransactionRepository(FireStoreDBContext context, IAccountsRepository accountsRepository)
        {
            _context = context;
            _accountsRepository = accountsRepository;
        }
        public async Task<bool> Create(string code, string userId, string name, string action, double amount)
        {
            double transactionAmount = 0;
            if (!string.IsNullOrEmpty(action) && !string.Equals(action.ToLower().Trim(), "retrait"))
            {

                List<ReservationDocument>? existingReservations =
                    await _context.GetByKeywordAsync<ReservationDocument>("Event Reservations", "Code", code);
                if (existingReservations != null && existingReservations.Count > 0)
                {
                    double packageAmount = (double)existingReservations.FirstOrDefault()!.ReservationPackage?.Amount!;
                    int numberOfTicket = (int)existingReservations.FirstOrDefault()!.TotalParticipants!;
                    double total = packageAmount * numberOfTicket;
                    double com = total * 8 / 100;
                    transactionAmount = total - com;
                }
                // edit user account
                bool edited = await _accountsRepository.Edit(userId!, transactionAmount, 0, false);
            }
            else if (!string.IsNullOrEmpty(action) && string.Equals(action.ToLower().Trim(), "retrait"))
            {
                bool edited = await _accountsRepository.Edit(userId!, amount, 1, false);
            }

            //envois de mail.

            return await _context.CreateAsync("Transactions", new TransactionDocument()
            {
                Id = Guid.NewGuid().ToString(),
                UserId = userId,
                Name = name,
                Action = action,
                Amount = !string.IsNullOrEmpty(action) && !string.Equals(action.ToLower().Trim(), "retrait") ?
                transactionAmount : amount,
                Description = !string.IsNullOrEmpty(action) && !string.Equals(action.ToLower().Trim(), "retrait") ? "Paiement effectué sur votre compte utilisateur"
                        : "Retrait effectué sur votre compte utilisateur",
                CreatedDate = DateTime.Now.ToUniversalTime(),
                ModifiedDate = DateTime.Now.ToUniversalTime(),
                Deleted = false

            }) != null;
        }


        public async Task<bool> CreateCashTransaction(string code, string userId,
            string name, string action, double amount)
        {
            double transactionAmount = 0;
            if (!string.IsNullOrEmpty(action) && !string.Equals(action.ToLower().Trim(), "retrait"))
            {
                List<ReservationDocument>? existingReservations = await _context.GetByKeywordAsync<ReservationDocument>("Event Reservations", "Code", code);
                if (existingReservations != null && existingReservations.Count > 0)
                {
                    double packageAmount = (double)existingReservations.FirstOrDefault()!
                        .ReservationPackage?.Amount!;

                    transactionAmount = packageAmount;
                }
                // edit user account
                bool edited = await _accountsRepository.Edit(userId!, transactionAmount, 0, true);
            }
            else if (!string.IsNullOrEmpty(action) && string.Equals(action.ToLower().Trim(), "retrait"))
            {
                bool edited = await _accountsRepository.Edit(userId!, amount, 1, true);
            }

            //envois de mail.

            return await _context.CreateAsync("Transactions", new TransactionDocument()
            {
                Id = Guid.NewGuid().ToString(),
                UserId = userId,
                Name = name,
                Action = action,
                Amount = !string.IsNullOrEmpty(action) && !string.Equals(action.ToLower().Trim(), "retrait") ?
                transactionAmount : amount,
                Description = !string.IsNullOrEmpty(action) &&
                !string.Equals(action.ToLower().Trim(), "retrait") ?
                "Paiement en cash effectué sur votre compte utilisateur"
                : "Retrait en cash effectué sur votre compte utilisateur",
                CreatedDate = DateTime.Now.ToUniversalTime(),
                ModifiedDate = DateTime.Now.ToUniversalTime(),
                Deleted = false

            }) != null;
        }

        public async Task<List<TransactionResult>> GetAllUserTransactions(string userId, int pageNumber, int numberPerPage)
        {
            return (from trans in await _context.GetByKeywordAsync<TransactionDocument>("Transactions", "UserId", userId)
                    select new TransactionResult()
                    {
                        Id = trans.Id,
                        UserId = userId,
                        Name = trans.Name,
                        Action = trans.Action,
                        Amount = trans.Amount,
                        Description = trans.Description,
                        CreatedDate = trans.CreatedDate,
                    })
                    .ToList()
                    .OrderByDescending(x => x.CreatedDate)
                    .Skip(pageNumber * numberPerPage - numberPerPage)
                    .Take(numberPerPage)
                    .ToList();
        }
    }
}
