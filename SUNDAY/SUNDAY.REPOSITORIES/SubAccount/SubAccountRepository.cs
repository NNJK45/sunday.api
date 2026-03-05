using Firebase.Auth;
using FirebaseAdmin.Auth;
using Google.Cloud.Firestore;
using Hangfire;
using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.Manager;
using SUNDAY.DAL.Models.Roles;
using SUNDAY.DAL.Models.SubAccount;
using SUNDAY.DTO.SubAccount.Requests;
using SUNDAY.DTO.SubAccount.Results;
using SUNDAY.REPOSITORIES.SubAccount.Interfaces;
using SUNDAY.TOOLS.MailsSender.MailsSender.interfaces;

namespace SUNDAY.REPOSITORIES.SubAccount
{
    public class SubAccountRepository : ISubAccountRepository
    {

        private readonly FireStoreDBContext _context;
        private readonly IMailsSenderService _mailsSenderService;


        public SubAccountRepository(FireStoreDBContext context,
            FirebaseAuthClient firebaseAuthClient, IMailsSenderService mailsSenderService)
        {
            _context = context;
            _mailsSenderService = mailsSenderService;
        }


        public async Task<EditSubAccountResult?> Create(EditSubAccountRequest request)
        {
            EditSubAccountResult? result = null;
            UserRecord? user = null;
            string password = string.Empty;
            string userId = string.Empty;
            try
            {
                UserRecord existingUser = await FirebaseAuth.DefaultInstance.GetUserByEmailAsync(request.Email);
                password = existingUser.Disabled == false ?
                "Utiliser votre mot de passe actuel sur la plateforme" :
                Guid.NewGuid().ToString()
               .Replace("-", "0$")
               .Substring(0, 12)
               .ToUpper();
                userId = existingUser.Disabled == false ?
                    existingUser.Uid :
                    Guid.NewGuid().ToString();
                if (existingUser.Disabled == true)
                {
                    UserRecordArgs args = new UserRecordArgs
                    {
                        Uid = existingUser.Uid,
                        Disabled = false,
                        EmailVerified = true
                    };

                    user = await FirebaseAuth.DefaultInstance.UpdateUserAsync(args);
                }
                else user = existingUser!;
            }
            catch (Exception e)
            {
                password = Guid.NewGuid().ToString()
               .Replace("-", "0$")
               .Substring(0, 12)
               .ToUpper();
                userId = Guid.NewGuid().ToString();
                UserRecordArgs args = new UserRecordArgs
                {
                    Uid = userId,
                    Email = request.Email,
                    Password = password,
                    DisplayName = request.FullName,
                    PhoneNumber = request.PhoneNumber,
                    EmailVerified = true
                };
                user = await FirebaseAuth.DefaultInstance.CreateUserAsync(args);
                if (user != null)
                {
                    bool create = await _context.CreateAsync<RoleDocument>("Roles", new RoleDocument()
                    {
                        Id = Guid.NewGuid().ToString(),
                        UserId = userId,
                        Role = "Manager",
                        Code = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 6).ToUpper(),
                        CreatedDate = DateTime.Now.ToUniversalTime(),
                        ModifiedDate = DateTime.Now.ToUniversalTime(),
                        Deleted = false

                    }) != null;
                }

            }

            List<SubAccountDocument>? subAccountDocuments =
                await _context.GetByKeywordAsync<SubAccountDocument>("Sub Account", "AccountId", request.Id);
            SubAccountDocument? existDoc = (from acc in subAccountDocuments
                                            where acc.EmailAddress == request.Email
                                            select acc).FirstOrDefault();
            if (existDoc == null)
            {
                bool created = await _context.CreateAsync("Sub Account", new SubAccountDocument()
                {
                    Id = Guid.NewGuid().ToString(),
                    AccountId = request.Id,
                    SubAccountId = userId,
                    FullName = request.FullName,
                    EmailAddress = request.Email,
                    PhoneNumber = request.PhoneNumber,
                    Role = request.Role,
                    CreatedDate = DateTime.UtcNow.ToUniversalTime(),
                    ModifiedDate = DateTime.UtcNow.ToUniversalTime(),
                    Deleted = false

                }) != null;

                if (created)
                {
                    UserRecord manager = await FirebaseAuth.DefaultInstance.GetUserAsync(request.Id);
                    BackgroundJob.Enqueue(() =>
                    _mailsSenderService.SendCreateSubAccountMailMessage("french", request.FullName, request.Email, password, manager.DisplayName, request.Role));
                }


            }
            else
            {

                Dictionary<FieldPath, object> updatedAccount = new Dictionary<FieldPath, object>()
                {
                    {new FieldPath("FullName"), request.FullName!},
                    {new FieldPath("Role"), request.Role! },
                    {new FieldPath("ModifiedDate"), DateTime.UtcNow.ToUniversalTime() }
                };

                await _context.UpdateFieldsAsync<SubAccountDocument>("Sub Account", existDoc.Id!, updatedAccount);

                UserRecord manager = await FirebaseAuth.DefaultInstance.GetUserAsync(request.Id);
                BackgroundJob.Enqueue(() =>
                    _mailsSenderService.SendCreateSubAccountMailMessage("french", request.FullName, request.Email, password, manager.DisplayName, request.Role));

            }
            result = new EditSubAccountResult()
            {
                EmailAddress = request.Email,
                PhoneNumber = request.PhoneNumber,
                Password = password
            };

            return result;
        }


        public async Task<List<SubAccountResult>?> GetAccountAll(string userId, int pageNumber, int numberPerPage)
        {
            int toSkip = pageNumber * numberPerPage - numberPerPage;
            List<SubAccountResult>? accounts = null;
            try
            {
                accounts = (from acc in await _context.GetByKeywordAsync<SubAccountDocument>("Sub Account", "AccountId", userId)
                            orderby acc.CreatedDate descending
                            select new SubAccountResult()
                            {
                                Id = acc.Id,
                                Name = acc.FullName,
                                EmailAddress = acc.EmailAddress,
                                Thumbnail = FirebaseAuth.DefaultInstance.GetUserAsync(acc.SubAccountId).Result.PhotoUrl,
                                Role = acc.Role

                            }).ToList().Skip(toSkip).Take(numberPerPage).ToList();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return accounts;
        }



        public async Task<List<SubAccountRoleResult>> GetRoleAll(string userId)
        {
            List<SubAccountRoleResult> results = new List<SubAccountRoleResult>();
            List<SubAccountDocument>? accounts = await _context.GetByKeywordAsync<SubAccountDocument>("Sub Account", "AccountId", userId);
            if (accounts != null && accounts.Count() > 0)
            {
                var group = accounts.GroupBy(acc => acc.Role);
                if (group != null && group.Count() > 0)
                {
                    foreach (var items in group)
                    {
                        List<SubAccountResult> sAccs = new List<SubAccountResult>();
                        foreach (var item in items)
                        {
                            sAccs.Add(new SubAccountResult()
                            {
                                Id = item.Id,
                                Name = item.FullName,
                                EmailAddress = item.EmailAddress,
                                Thumbnail = FirebaseAuth.DefaultInstance.GetUserAsync(item.SubAccountId).Result.PhotoUrl,
                                Role = item.Role

                            });
                        }
                        results.Add(new SubAccountRoleResult()
                        {
                            Role = items.FirstOrDefault()!.Role,
                            Total = items.Count(),
                            Accounts = sAccs
                        });
                    }
                }
            }
            return results;
        }

        public async Task<SubAccountResult> GetSubAccountById(string subAccountId)
        {
            SubAccountDocument? sAccount = await _context.GetByIdAsync<SubAccountDocument>("Sub Account", subAccountId);
            return new SubAccountResult()
            {
                Id = subAccountId,
                AccountId = sAccount!.AccountId,
                Name = sAccount!.FullName,
                Role = sAccount!.Role,
            };
        }

        public async Task<bool> Update(EditSubAccountRequest request)
        {
            bool updated = false;
            SubAccountDocument? doc = await _context.GetByIdAsync<SubAccountDocument>("Sub Account", request.Id);
            await FirebaseAuth.DefaultInstance.UpdateUserAsync(new UserRecordArgs()
            {
                Uid = doc?.SubAccountId,
                DisplayName = request.FullName
            });
            Dictionary<FieldPath, object> updatedAccount = new Dictionary<FieldPath, object>()
            {
                {new FieldPath("FullName"), request.FullName!},
                {new FieldPath("Role"), request.Role! },
                {new FieldPath("ModifiedDate"), DateTime.UtcNow.ToUniversalTime() }
            };

            updated = await _context.UpdateFieldsAsync<SubAccountDocument>("Sub Account", request.Id!, updatedAccount) != null;
            return updated;
        }

        public async Task<bool> Delete(string accountId, string subAccountId)
        {
            bool deleted = false;
            SubAccountDocument? doc = await _context.GetByIdAsync<SubAccountDocument>("Sub Account", subAccountId);
            if (doc != null && doc.AccountId.Equals(accountId))
            {
                Dictionary<FieldPath, object> updatedAccount = new Dictionary<FieldPath, object>()
                    {
                        {new FieldPath("Deleted"), true },
                        {new FieldPath("ModifiedDate"), DateTime.UtcNow.ToUniversalTime() }
                    };

                deleted = await _context.UpdateFieldsAsync<SubAccountDocument>("Sub Account", subAccountId, updatedAccount) != null;
                if (deleted)
                {
                    UserRecord manager = await FirebaseAuth.DefaultInstance.GetUserAsync(doc?.AccountId);
                    BackgroundJob.Enqueue(() =>
                    _mailsSenderService.SendRemoveSubAccountMailMessage("french", doc!.EmailAddress, doc!.FullName, manager.DisplayName, doc!.Role)
                    );
                }
            }
            return deleted;
        }

        public async Task<List<AccountAssociatResult>?> GetAssociatUserAccount(string userId)
        {
            List<AccountAssociatResult>? results = null;
            List<SubAccountDocument>? subAccounts = await _context.GetByKeywordAsync<SubAccountDocument>("Sub Account", "SubAccountId", userId);
            if (subAccounts != null)
            {
                results = new List<AccountAssociatResult>();

                foreach (SubAccountDocument subAccount in subAccounts)
                {
                    UserRecord? user = await FirebaseAuth.DefaultInstance.GetUserAsync(subAccount.AccountId);
                    ManagerDocument? manager = await _context.GetByIdAsync<ManagerDocument>("Managers", subAccount.AccountId);
                    if (manager != null)
                    {
                        results.Add(new AccountAssociatResult()
                        {
                            Id = subAccount.AccountId,
                            Name = manager.AccountType.ToLower().Trim().Equals("particulier") ? manager.FullName : manager.CompagnyName,
                            EmailAddress = user?.Email ?? "",
                            Thumbnail = user?.PhotoUrl ?? "",
                            Role = subAccount.Role,
                        });
                    }
                    else
                    {

                        if (user != null)
                        {
                            results.Add(new AccountAssociatResult()
                            {
                                Id = subAccount.AccountId,
                                Name = user?.DisplayName ?? "",
                                EmailAddress = user?.Email ?? "",
                                Thumbnail = user?.PhotoUrl ?? "",
                                Role = subAccount.Role
                            });
                        }
                    }
                }
            }
            return results;
        }
    }
}
