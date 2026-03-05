using Firebase.Storage;
using SUNDAY.TOOLS.Storage.Interfaces;

namespace SUNDAY.TOOLS.Storage
{
    public class StorageUtilsServices : IStorageUtilsServices
    {

        public StorageUtilsServices() { }

        public async Task<string> StoreOnFirebaseStorageBucket(string base64, string fileName)
        {
            var downloadUrl = "";

            var keyName = $"{Guid.NewGuid().ToString().Replace("-", "").Substring(0, 6).ToLower()}.{fileName}";
            var file = Convert.FromBase64String(base64);
            using (var memoryStream = new MemoryStream(file))
            {
                // Construct FirebaseStorage with path to where you want to upload the file and put it there
                var task = new FirebaseStorage("sunday-80a20.appspot.com")
                 .Child(keyName)
                 .PutAsync(memoryStream);

                // Track progress of the upload
                task.Progress.ProgressChanged += (s, e) => Console.WriteLine($"Progress: {e.Percentage} %");

                // Await the task to wait until upload is completed and get the download url
                downloadUrl = await task;
            }
            return await Task.FromResult(downloadUrl);

        }
    }
}
