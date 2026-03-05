using Firebase.Auth;
using FirebaseAdmin.Auth;
using Google.Cloud.Firestore;
using Hangfire;
using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.Account;
using SUNDAY.DAL.Models.Contact;
using SUNDAY.DAL.Models.Event;
using SUNDAY.DAL.Models.Location;
using SUNDAY.DAL.Models.Manager;
using SUNDAY.DAL.Models.Pricing;
using SUNDAY.DAL.Models.Reservation;
using SUNDAY.DAL.Models.Roles;
using SUNDAY.DAL.Models.SubAccount;
using SUNDAY.DAL.Models.Transaction;
using SUNDAY.DTO.Authentication.Requests;
using SUNDAY.DTO.Authentication.Results;
using SUNDAY.DTO.Contact.Requests;
using SUNDAY.REPOSITORIES.Authentication.Interfaces;
using SUNDAY.REPOSITORIES.Contacts.Interfaces;
using SUNDAY.REPOSITORIES.Roles.Interfaces;
using SUNDAY.TOOLS.Crypto;
using SUNDAY.TOOLS.MailsSender.MailsSender.interfaces;
using DateTime = System.DateTime;

namespace SUNDAY.REPOSITORIES.Authentication
{
    public class AuthenticationRepository : IAuthenticationRepository
    {

        private readonly FirebaseAuthClient _firebaseAuthClient;
        private readonly FireStoreDBContext _context;
        private readonly IRoleRepository _roleRepository;
        private readonly IContactRepository _contactRepository;
        private readonly IMailsSenderService _mailsSenderService;
        public AuthenticationRepository(
            FireStoreDBContext context,
        FirebaseAuthClient firebaseAuthClient, IContactRepository contactRepository,
            IRoleRepository roleRepository, IMailsSenderService mailsSenderService)
        {
            _firebaseAuthClient = firebaseAuthClient;
            _context = context;
            _roleRepository = roleRepository;
            _contactRepository = contactRepository;
            _mailsSenderService = mailsSenderService;
        }

        public async Task<bool> ActivateAccount(string activationCode)
        {
            string code = activationCode.Decrypt();
            bool activated = false;
            RoleDocument? currentRole = await this._roleRepository.GetRoleByCode(code);
            if (currentRole != null)
            {
                UserRecordArgs args = new UserRecordArgs
                {
                    Uid = currentRole.UserId,
                    EmailVerified = true,
                };

                activated = await FirebaseAuth.DefaultInstance.UpdateUserAsync(args) != null;
            }
            return activated;
        }

        public async Task<bool> ChangePassword(PasswordRequest request)
        {
            UserRecordArgs args = new UserRecordArgs
            {
                Uid = request.UserId,
                Password = request.Password
            };

            return await FirebaseAuth.DefaultInstance.UpdateUserAsync(args) != null;
        }

        public Task ForgotAsync(string username)
        {
            return _firebaseAuthClient.ResetEmailPasswordAsync(username);
        }




        public async Task<AuthResult?> LoginAsync(string username, string password)
        {
            AuthResult? user = default;
            UserCredential? userCredentials = null;

            userCredentials = await _firebaseAuthClient.SignInWithEmailAndPasswordAsync(username, password);

            if ((userCredentials != null && userCredentials.User.Info.IsEmailVerified) ||
                (userCredentials != null && _roleRepository.GetRoleByUser(userCredentials.User.Info.Uid).Result != null &&
                _roleRepository.GetRoleByUser(userCredentials.User.Info.Uid).Result!.CreatedDate.AddDays(1) > DateTime.UtcNow))
            {
                user = new AuthResult()
                {
                    Id = userCredentials.User.Info.Uid,
                    Name = userCredentials != null
                    && userCredentials.User != null
                    && userCredentials.User.Info != null
                    && userCredentials.User.Info.DisplayName != null
                    && userCredentials.User.Info.DisplayName.Length > 0
                    ? userCredentials.User.Info.DisplayName
                    : $"{userCredentials!.User!.Info!.FirstName} {userCredentials.User.Info.LastName}",
                    EmailAddress = userCredentials.User.Info.Email,
                    Thumbnail = userCredentials.User.Info.PhotoUrl,
                    Role = await _roleRepository.GetUserRole(userCredentials.User.Info.Uid)

                };
            }

            return user;
        }


        public void LogoutAsync() => _firebaseAuthClient.SignOut();


        public async Task<AuthResult?> RegisterAsync(string fullName, string username,
            string phoneNumber, string password)
        {
            RoleDocument? newRole = null;
            UserRecord user = null;
            if (phoneNumber.StartsWith("00"))
                phoneNumber = "+" + phoneNumber.Substring(2, phoneNumber.Length - 2);
            try
            {
                UserRecord existingUser = await FirebaseAuth.DefaultInstance.GetUserByEmailAsync(username);
                UserRecordArgs args = new UserRecordArgs
                {
                    Uid = existingUser.Uid,
                    DisplayName = fullName,
                    Disabled = false,
                    EmailVerified = true,
                    PhoneNumber = phoneNumber,
                    Password = password
                };

                user = await FirebaseAuth.DefaultInstance.UpdateUserAsync(args);

                List<ContactDocument>? contacts = await _context.GetByKeywordAsync<ContactDocument>("Contacts", "UserId", user.Uid);


                Dictionary<FieldPath, object> updatedContactFields = new Dictionary<FieldPath, object>()
                {
                    { new FieldPath("Deleted"), false },
                    { new FieldPath("ModifiedDate"), DateTime.Now.ToUniversalTime() }
                };
                bool up = await _context.UpdateFieldsAsync
                    <ContactDocument>("Contacts", contacts?.FirstOrDefault()?.Id!, updatedContactFields) != null;



                List<RoleDocument>? roles = await _context.GetByKeywordAsync<RoleDocument>("Roles", "UserId", user.Uid);
                Dictionary<FieldPath, object> updatedRoleFields = new Dictionary<FieldPath, object>()
                {
                    { new FieldPath("Deleted"), false },
                    { new FieldPath("ModifiedDate"), DateTime.Now.ToUniversalTime() }
                };
                bool up1 = await _context.UpdateFieldsAsync
                    <RoleDocument>("Roles", roles?.FirstOrDefault()?.Id!, updatedRoleFields) != null;

                newRole = roles?.FirstOrDefault();
            }
            catch (Exception e)
            {
                //bool sended = _mailsSenderService.SendRegistrationMailMessage("french", fullName, username).Result;
                // Créer un nouvel utilisateur avec l'e-mail et le mot de passe
                UserRecordArgs args = new UserRecordArgs
                {
                    Uid = Guid.NewGuid().ToString(),
                    Email = username,
                    Password = password,
                    DisplayName = fullName,
                    PhoneNumber = phoneNumber,
                    EmailVerified = false
                };

                user = await FirebaseAuth.DefaultInstance.CreateUserAsync(args);

                newRole = new RoleDocument()
                {
                    Id = Guid.NewGuid().ToString(),
                    UserId = user.Uid,
                    Role = "User",
                    Code = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 6).ToUpper(),
                    CreatedDate = DateTime.Now.ToUniversalTime(),
                    ModifiedDate = DateTime.Now.ToUniversalTime(),
                    Deleted = false

                };

                await _contactRepository.Create(new ContactRequest()
                {
                    Id = Guid.NewGuid().ToString(),
                    UserId = user.Uid,
                    PhoneNumber = phoneNumber,
                    WhatsAppPhoneNumber = phoneNumber,
                    EmailAddress = username,
                    UseToContactMe = true,
                });

                await _roleRepository.Create(newRole);
            }


            BackgroundJob.Enqueue(() => _mailsSenderService.SendRegistrationMailMessage("french", fullName, username, newRole.Code));
            //bool sended = await _mailsSenderService.SendRegistrationMailMessage("french", fullName, username, newRole.Code);

            return new AuthResult()
            {
                Id = user!.Uid,
                Name = user.DisplayName,
                EmailAddress = user.Email,
                Thumbnail = user.PhotoUrl,
                Role = newRole?.Role

            };
        }

        public async Task RemoveAccountAsync(string userId)
        {
            var user = await FirebaseAuth.DefaultInstance.GetUserAsync(userId);
            UserRecordArgs args = new UserRecordArgs
            {
                Uid = userId,
                Disabled = true,
            };

            await FirebaseAuth.DefaultInstance.UpdateUserAsync(args);

            List<EventDocument>? events = await _context.GetByKeywordAsync<EventDocument>("Events", "UserId", userId);
            if (events is not null)
            {
                foreach (var item in events!)
                {
                    await _context.UpdateFieldsAsync<EventDocument>("Events", item.Id!, new Dictionary<FieldPath, object>()
                                            {
                                                { new FieldPath("Deleted"), true }
                                            });
                }
            }

            List<PricingDocument>? packages = await _context.GetByKeywordAsync<PricingDocument>("Users Pricing", "UserId", userId);
            if (packages is not null)
            {
                foreach (var item in packages!)
                {
                    await _context.UpdateFieldsAsync<PricingDocument>("Users Pricing", item.Id!, new Dictionary<FieldPath, object>()
                                            {
                                                { new FieldPath("Deleted"), true }
                                            });
                }
            }


            List<ReservationDocument>? reservations = await _context.GetByKeywordAsync<ReservationDocument>("Event Reservations", "EventManager", userId);
            if (reservations is not null)
            {
                foreach (var item in reservations!)
                {
                    await _context.UpdateFieldsAsync<ReservationDocument>("Event Reservations", item.Id!, new Dictionary<FieldPath, object>()
                                            {
                                                { new FieldPath("Deleted"), true }
                                            });
                }
            }

            List<ContactDocument>? contacts = await _context.GetByKeywordAsync<ContactDocument>("Contacts", "UserId", userId);
            if (contacts is not null)
            {
                foreach (var item in contacts!)
                {
                    await _context.UpdateFieldsAsync<ContactDocument>("Contacts", item.Id!, new Dictionary<FieldPath, object>()
                                            {
                                                { new FieldPath("Deleted"), true }
                                            });
                }
            }


            List<LocationDocument>? locations = await _context.GetByKeywordAsync<LocationDocument>("Locations", "UserId", userId);
            if (locations is not null)
            {
                foreach (var item in locations!)
                {
                    await _context.UpdateFieldsAsync<LocationDocument>("Locations", item.Id!, new Dictionary<FieldPath, object>()
                                            {
                                                { new FieldPath("Deleted"), true }
                                            });
                }
            }

            List<TransactionDocument>? transactions = await _context.GetByKeywordAsync<TransactionDocument>("Transactions", "UserId", userId);
            if (transactions is not null)
            {
                foreach (var item in transactions!)
                {
                    await _context.UpdateFieldsAsync<TransactionDocument>("Transactions", item.Id!, new Dictionary<FieldPath, object>()
                                            {
                                                { new FieldPath("Deleted"), true }
                                            });
                }
            }

            List<RoleDocument>? roles = await _context.GetByKeywordAsync<RoleDocument>("Roles", "UserId", userId);
            if (roles is not null)
            {
                foreach (var item in roles!)
                {
                    await _context.UpdateFieldsAsync<RoleDocument>("Roles", item.Id!, new Dictionary<FieldPath, object>()
                                            {
                                                { new FieldPath("Deleted"), true }
                                            });
                }
            }

            ManagerDocument? manager = await _context.GetByIdAsync<ManagerDocument>("Managers", userId);
            if (manager is not null)
            {
                await _context.UpdateFieldsAsync<ManagerDocument>("Managers", manager.Id!, new Dictionary<FieldPath, object>()
                                            {
                                                { new FieldPath("Deleted"), true }
                                            });
            }

            SubAccountDocument? subAccount = await _context.GetByIdAsync<SubAccountDocument>("Sub Account", userId);

            if (subAccount is not null)
            {
                await _context.UpdateFieldsAsync<ManagerDocument>("Sub Account", subAccount.Id!, new Dictionary<FieldPath, object>()
                                            {
                                                { new FieldPath("Deleted"), true }
                                            });
            }

            List<AccountDocument>? accounts = await _context.GetByKeywordAsync<AccountDocument>("Accounts", "UserId", userId);
            if (accounts is not null)
            {
                foreach (var item in accounts!)
                {
                    await _context.UpdateFieldsAsync<AccountDocument>("Accounts", item.Id!, new Dictionary<FieldPath, object>()
                                            {
                                                { new FieldPath("Deleted"), true }
                                            });
                }
            }

            //await FirebaseAuth.DefaultInstance.DeleteUserAsync(userId);
            await _mailsSenderService.SendRemoveAccountMailMessage("french", manager!.FullName, user.Email);

        }

        public async Task<AuthResult?> SocialMediaRegisterAsync(string userId, string fullName,
            string username, string thumbnail)
        {
            UserRecord existingUser = await FirebaseAuth.DefaultInstance.GetUserByEmailAsync(username);
            bool userExistInInit = false;
            RoleDocument? newRole = null;
            string? userRole = "";
            if (existingUser is not null)
            {
                userRole = await _roleRepository.GetUserRole(existingUser.Uid);
                userExistInInit = true;
            }
            else
            {
                userRole = await _roleRepository.GetUserRole(userId);
            }

            if (userRole == null)
            {

                UserRecordArgs? args = null;
                // Créer un nouvel utilisateur avec l'e-mail et le mot de passe
                if (existingUser is null)
                {
                    args = new UserRecordArgs
                    {
                        Uid = userId,
                        Email = username,
                        Password = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 6),
                        DisplayName = fullName,
                        PhotoUrl = thumbnail,
                        EmailVerified = true
                    };
                    existingUser = await FirebaseAuth.DefaultInstance.CreateUserAsync(args);
                }

                if (existingUser != null)
                {
                    newRole = new RoleDocument()
                    {
                        Id = Guid.NewGuid().ToString(),
                        UserId = existingUser.Uid,
                        Role = "Manager",
                        CreatedDate = DateTime.Now.ToUniversalTime(),
                        ModifiedDate = DateTime.Now.ToUniversalTime(),
                        Deleted = false

                    };
                    if (newRole != null)
                    {
                        bool created = await _roleRepository.Create(newRole);
                        if (created == true) userRole = newRole.Role;
                        if (userExistInInit == false) BackgroundJob.Enqueue(() => _mailsSenderService.SendRegistrationMailMessage("french", fullName, username, ""));
                        //bool sended = await _mailsSenderService.SendRegistrationMailMessage("french", fullName, username, "");
                    }
                }
            }

            return new AuthResult()
            {
                Id = existingUser!.Uid,
                Name = existingUser.DisplayName,
                EmailAddress = existingUser.Email,
                Thumbnail = existingUser.PhotoUrl,
                Role = userRole is null || userRole.Length == 0 ? newRole?.Role : userRole

            };
        }
    }
}
