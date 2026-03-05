using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUNDAY.DTO.Images.Results
{
    public class FirebaseStorageImageResult
    {
        public string name { get; set; }
        public string bucket { get; set; }
        public string generation { get; set; }
        public string metageneration { get; set; }
        public string contentType { get; set; }
        public DateTime timeCreated { get; set; }
        public DateTime updated { get; set; }
        public string storageClass { get; set; }
        public string size { get; set; }
        public string md5Hash { get; set; }
        public string contentEncoding { get; set; }
        public string contentDisposition { get; set; }
        public string crc32c { get; set; }
        public string etag { get; set; }
        public string downloadTokens { get; set; }
    }
}
