using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUNDAY.TOOLS.Storage.Interfaces
{
    public interface IStorageUtilsServices
    {
        public Task<string> StoreOnFirebaseStorageBucket(string base64, string fileName);
    }
}
