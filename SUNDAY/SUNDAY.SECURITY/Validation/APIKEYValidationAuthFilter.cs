using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SUNDAY.SECURITY.Constants;
using SUNDAY.SECURITY.Validation.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUNDAY.SECURITY.Validation
{
    public class APIKEYValidationAuthFilter : IAuthorizationFilter
    {
        private readonly IValidationService _validationService;
        public APIKEYValidationAuthFilter(IValidationService validationService)
        {
            _validationService = validationService;
        }
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            string userApiKey = context.HttpContext.Request.Headers[Constant.ApiKeyHeaderName].ToString();
            if (string.IsNullOrWhiteSpace(userApiKey))
            {
                context.Result = new BadRequestResult();
                return;
            }
            if (!_validationService.IsValidApiKey(userApiKey))
                context.Result = new UnauthorizedResult();
        }
    }
}
