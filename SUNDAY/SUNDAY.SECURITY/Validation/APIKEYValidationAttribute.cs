using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUNDAY.SECURITY.Validation
{
    public class APIKEYValidationAttribute : ServiceFilterAttribute
    {
        public APIKEYValidationAttribute()
            : base(typeof(APIKEYValidationAuthFilter))
        {
        }
    }
}
