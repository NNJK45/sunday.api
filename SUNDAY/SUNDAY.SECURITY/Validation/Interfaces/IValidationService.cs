using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUNDAY.SECURITY.Validation.Interfaces
{
    public interface IValidationService
    {
        bool IsValidApiKey(string userApiKey);
    }
}
