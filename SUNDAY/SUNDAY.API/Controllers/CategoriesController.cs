using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.Category.Results;
using SUNDAY.REPOSITORIES.Categories.Interfaces;
using SUNDAY.SECURITY.Validation;

namespace SUNDAY.API.Controllers
{
    [Route("api/categories")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _categoriesRepository;
        public CategoriesController(ICategoryRepository categoriesRepository)
        {
            _categoriesRepository = categoriesRepository;
        }

        [HttpGet("categories")]
        [APIKEYValidation]
        public async Task<List<string>?> Get()
        {

            List<string>? result = default;
            try
            {
                result = await _categoriesRepository.Get();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return await Task.FromResult(result);
        }

        [HttpGet("categories/mobile")]
        [APIKEYValidation]
        public async Task<List<CategoryResult>?> GetMobile()
        {

            List<CategoryResult>? result = default;
            try
            {
                result = await _categoriesRepository.GetMobileCategory();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return await Task.FromResult(result);
        }

        [HttpPut("categories")]
        [APIKEYValidation]
        public async Task<bool> Update()
        {

            bool updated = default;
            try
            {
                updated = await _categoriesRepository.Update();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return await Task.FromResult(updated);
        }

    }
}
