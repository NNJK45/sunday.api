using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.Category;
using SUNDAY.DAL.Models.Commission;
using SUNDAY.DTO.Commission.Results;
using SUNDAY.REPOSITORIES.Commissions.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUNDAY.REPOSITORIES.Commissions
{
    public class CommissionRepository : ICommissionRepository
    {
        private readonly FireStoreDBContext _context;
        public CommissionRepository(FireStoreDBContext context)
        {
            _context = context;
        }

        public async Task<List<CommissionResult>> Get()
        {
            return (from com in await _context.GetAllAsync<CommissionDocument>("Commissions")
                    where com.Deleted == false
                    orderby com.Min ascending
                    select new CommissionResult()
                    {
                        Min = com.Min, 
                        Max = com.Max,
                        Percentage = com.Percentage
                    }).ToList();
        }
    }
}
