using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.Manager.Requests;
using SUNDAY.DTO.Manager.Results;
using SUNDAY.REPOSITORIES.Managers.Interfaces;
using SUNDAY.SECURITY.Validation;

namespace SUNDAY.API.Controllers
{
    [Route("api/managers")]
    [ApiController]
    public class ManagersController : ControllerBase
    {
        private readonly IManagerRepository _managerRepository;
        public ManagersController(IManagerRepository managerRepository)
        {
            _managerRepository = managerRepository;
        }

        [HttpPost("create")]
        [APIKEYValidation]
        public async Task<bool?> Create([FromBody] ManagerRequest request)
        {
            bool? created = false;
            try
            {
                created = await _managerRepository.Create(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return created;
        }

        [HttpPost("manager/update/thumbnail")]
        [APIKEYValidation]
        public async Task<bool?> UpdateThumbnail([FromBody] ThumbnailRequest thumbnail)
        {
            bool? updated = false;
            try
            {
                updated = await _managerRepository.UpdateProfileImage(thumbnail.UserId, thumbnail.Thumbnail);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return updated;
        }

        [HttpGet("manager")]
        [APIKEYValidation]
        public async Task<ManagerResult?> Get([FromQuery] string managerId)
        {
            ManagerResult? result = null;
            try
            {
                result = await _managerRepository.Get(managerId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return result;
        }

        [HttpGet("manager/check")]
        [APIKEYValidation]
        public async Task<bool> CheckProfileCompleted([FromQuery] string userId)
        {
            bool completed = false;
            try
            {
                completed = await _managerRepository.CheckProfileCompleted(userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return completed;
        }

        [HttpPost("update")]
        [APIKEYValidation]
        public async Task<bool?> Update([FromBody] ManagerRequest request)
        {
            bool? updated = false;
            try
            {
                updated = await _managerRepository.Update(request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return updated;
        }
    }
}
