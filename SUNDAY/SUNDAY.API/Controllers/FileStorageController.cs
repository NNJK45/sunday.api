using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.Storage.Requests;
using SUNDAY.SECURITY.Validation;
using SUNDAY.TOOLS.Storage.Interfaces;

namespace SUNDAY.API.Controllers
{
    [Route("api/filestorage")]
    [ApiController]
    public class FileStorageController : ControllerBase
    {
        private readonly IStorageUtilsServices _storageService;
        public FileStorageController(IStorageUtilsServices storageService)
        {
            _storageService = storageService;
        }

        [HttpPost("store")]
        [APIKEYValidation]
        public async Task<string> Store([FromBody] FileRequest request)
        {
            return await _storageService.StoreOnFirebaseStorageBucket(request.Base64, request.FileName);
        }
    }
}
