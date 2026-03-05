using Microsoft.Extensions.Configuration;
using SUNDAY.SECURITY.Constants;
using SUNDAY.SECURITY.Validation.Interfaces;

namespace SUNDAY.SECURITY.Validation
{
    public class ValidationService : IValidationService
    {
        private readonly IConfiguration _configuration;
        public ValidationService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public bool IsValidApiKey(string userApiKey)
        {
            if (string.IsNullOrWhiteSpace(userApiKey))
                return false;
            string? apiKey = _configuration[Constant.ApiKeyName];
            if (apiKey == null || apiKey != userApiKey)
                return false;
            return true;
        }
    }
}
