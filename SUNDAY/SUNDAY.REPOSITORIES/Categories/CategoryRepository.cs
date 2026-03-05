using Google.Cloud.Firestore;
using SUNDAY.DAL.Context;
using SUNDAY.DAL.Models.Category;
using SUNDAY.DTO.Category.Results;
using SUNDAY.DTO.Images.Results;
using SUNDAY.REPOSITORIES.Categories.Interfaces;
using SUNDAY.TOOLS.Https.Interfaces;

namespace SUNDAY.REPOSITORIES.Categories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly FireStoreDBContext _context;
        private readonly IHttpsUtilsServices _httpsUtilsService;
        public CategoryRepository(FireStoreDBContext context,
            IHttpsUtilsServices httpsUtilsServices)
        {
            _context = context;
            _httpsUtilsService = httpsUtilsServices;
        }

        public async Task<List<string>> Get()
        {
            return (from cat in await _context.GetAllAsync<CategoryDocument>("Categories")
                    where cat.Deleted == false
                    select cat.Name).ToList();
        }

        public async Task<List<CategoryResult>> GetMobileCategory()
        {
            return (from cat in await _context.GetAllAsync<CategoryDocument>("Categories")
                    where cat.Deleted == false
                    select new CategoryResult()
                    {

                        Name = cat.Name!,
                        Thumbnail = cat.Thumbnail!,
                    }).ToList();
        }

        public async Task<bool> Update()
        {
            bool updated = false;
            List<CategoryDocument>? docs = await _context.GetAllAsync<CategoryDocument>("Categories");
            if (docs is not null && docs.Any())
            {
                int count = 0;
                foreach (CategoryDocument doc in docs)
                {
                    string catThumbnail = await GetEventDefaultImageBaseOnCategory(doc.Name!.Replace("/", "") + ".jpg");
                    bool isUpdate = await _context.UpdateFieldsAsync<CategoryDocument>("Categories", doc.Id!, new Dictionary<FieldPath, object>()
                                            {
                                                { new FieldPath("Thumbnail"), catThumbnail }
                                            }) != null;
                    if (isUpdate)
                    {
                        count++;
                    }
                }
                updated = count == docs.Count ? true : false;
            }

            return updated;
        }


        private async Task<string> GetEventDefaultImageBaseOnCategory(string category)
        {
            string url = "";
            FirebaseStorageImageResult? result =
                await _httpsUtilsService.GetBySingle<FirebaseStorageImageResult>(
                    $"https://firebasestorage.googleapis.com/v0/b/sunday-80a20.appspot.com/o/Categories%2F{category}");
            if (result != null)
                url = $"https://firebasestorage.googleapis.com/v0/b/sunday-80a20.appspot.com/o/Categories%2F{category}?alt=media&token=" + result.downloadTokens;

            return url;
        }

    }
}
