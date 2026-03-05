using SUNDAY.DTO.Category.Results;

namespace SUNDAY.REPOSITORIES.Categories.Interfaces
{
    public interface ICategoryRepository
    {
        public Task<List<string>> Get();
        public Task<bool> Update();

        public Task<List<CategoryResult>> GetMobileCategory();
    }
}
