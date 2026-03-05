using Hangfire;
using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.Authentication.Requests;
using SUNDAY.DTO.Authentication.Results;
using SUNDAY.REPOSITORIES.Authentication.Interfaces;
using SUNDAY.SECURITY.Validation;

namespace SUNDAY.API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationRepository _authenticationRepository;
        public AuthenticationController(IAuthenticationRepository authenticationRepository)
        {
            _authenticationRepository = authenticationRepository;
        }

        [HttpPost("register")]
        [APIKEYValidation]
        public async Task<AuthResult?> RegisterAsync(RegisterDTO auth)
        {
            AuthResult? user = default;
            try
            {
                user = await this._authenticationRepository.RegisterAsync(
                    auth.FullName,
                    auth.Email,
                    auth.PhoneNumber,
                    auth.Password);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }

            return await Task.FromResult(user);
        }



        [HttpPost("login")]
        [APIKEYValidation]
        public async Task<AuthResult?> LoginAsync(LoginDTO auth)
        {
            AuthResult? user = default;
            try
            {
                user = await this._authenticationRepository.LoginAsync(auth.Email, auth.Password);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }

            return await Task.FromResult(user);

        }



        [HttpGet("logout")]
        [APIKEYValidation]
        public bool LogoutAsync()
        {
            try
            {
                this._authenticationRepository.LogoutAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return true;
        }

        [HttpGet("activate")]
        //[APIKEYValidation]
        public async Task<bool> ActivateAccount([FromQuery] string code)
        {
            bool activated = false;
            try
            {
                activated = await this._authenticationRepository.ActivateAccount(code);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return activated;
        }

        [HttpPost("remove/account")]
        [APIKEYValidation]
        public async Task<bool> RemoveAccountAsync([FromBody] RemoveUserRequest user)
        {
            try
            {
                BackgroundJob.Enqueue(() => _authenticationRepository.RemoveAccountAsync(user.UserId));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return await Task.FromResult(true);
        }


        [HttpGet("forgot")]
        [APIKEYValidation]
        public async Task<bool> ForgotAsync(string email)
        {
            try
            {
                await this._authenticationRepository.ForgotAsync(email);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return true;
        }

        [HttpPost("change")]
        [APIKEYValidation]
        public async Task<bool> ChangeAsync([FromBody] PasswordRequest request)
        {
            bool changed = false;
            try
            {
                changed = await this._authenticationRepository.ChangePassword(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return changed;
        }



        [HttpPost("social/media/register")]
        [APIKEYValidation]
        public async Task<AuthResult?> SocialMediaRegisterAsync(RegisterDTO auth)
        {
            AuthResult? user = default;
            try
            {
                user = await this._authenticationRepository.SocialMediaRegisterAsync(
                    auth.PhoneNumber,
                    auth.FullName,
                    auth.Email,
                    auth.Password);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }

            return await Task.FromResult(user);
        }

    }
}
