using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SUNDAY.REPOSITORIES.Authentication.Interfaces;
using SUNDAY.REPOSITORIES.Roles.Interfaces;

namespace SUNDAY.API.Controllers
{
    [Route("api/roles")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IRoleRepository _roleRepository;
        public RoleController(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }
    }


}
