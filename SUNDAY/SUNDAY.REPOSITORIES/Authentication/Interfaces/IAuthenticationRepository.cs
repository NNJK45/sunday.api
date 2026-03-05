using SUNDAY.DTO.Authentication.Requests;
using SUNDAY.DTO.Authentication.Results;

namespace SUNDAY.REPOSITORIES.Authentication.Interfaces
{
    public interface IAuthenticationRepository
    {
        Task<AuthResult?> RegisterAsync(string fullName, string username,
            string phoneNumber, string password);
        Task<AuthResult?> LoginAsync(string username, string password);
        void LogoutAsync();
        Task ForgotAsync(string username);

        Task<AuthResult?> SocialMediaRegisterAsync(string userId, string fullName,
            string username, string thumbnail);

        Task<bool> ChangePassword(PasswordRequest request);

        Task<bool> ActivateAccount(string code);

        Task RemoveAccountAsync(string userId);
    }
}
