using SUNDAY.DTO.Commission.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUNDAY.REPOSITORIES.Commissions.Interfaces
{
    public interface ICommissionRepository
    {
        Task<List<CommissionResult>> Get();
    }
}
