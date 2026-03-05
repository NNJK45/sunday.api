using SUNDAY.DAL.Models.Manager;
using SUNDAY.DTO.Manager.Requests;
using SUNDAY.DTO.Manager.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUNDAY.REPOSITORIES.Managers.Interfaces
{
    public interface IManagerRepository
    {
        Task<bool> Create(ManagerRequest request);
        Task<bool> Update(ManagerRequest request);
        Task<bool> UpdateProfileImage(string userId, string thubmnail);
        Task<bool> Remove(string managerId);
        Task<ManagerResult> Get(string managerId);
        Task<bool> CheckProfileCompleted(string userId);

        


    }
}
