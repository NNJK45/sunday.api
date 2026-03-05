using Newtonsoft.Json;
using SUNDAY.TOOLS.Https.Interfaces;
using System.Text;

namespace SUNDAY.TOOLS.Https
{
    public class HttpsUtilsServices : IHttpsUtilsServices
    {

        public HttpsUtilsServices() { }


        /// <summary>
        ///  method that are needed to retrieve a single response
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="url"></param>
        /// <returns></returns>
        public async Task<T?> GetBySingle<T>(string url)
        {
            T? TObject = default(T);
            using (HttpClient Client = new HttpClient())
            {
                Client.DefaultRequestHeaders.Add("Content-Type", "application/json");
                Client.DefaultRequestHeaders.Add("Accept", "application/json");
                HttpResponseMessage message = await Client.GetAsync(url);
                string s = await message.Content.ReadAsStringAsync();
                TObject = JsonConvert.DeserializeObject<T>(s);

            }
            return TObject;
        }

        /// <summary>
        /// Post the object
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="U"></typeparam>
        /// <param name="url"></param>
        /// <param name="newT"></param>
        /// <returns></returns>
        public async Task<U?> Post<T, U>(string url, T newT, int action = 0)
        {
            U? UObject = default(U);
            using (HttpClient Client = new HttpClient())
            {
                //Client.DefaultRequestHeaders.Add("Content-Type", "application/json");
                Client.DefaultRequestHeaders.Add("Accept", "application/json");

                if (action == 0)
                    Client.DefaultRequestHeaders.Add("X-PRIVATE-KEY", "SbtPtWYCfeY4anHfY6S1jWyp9NsSlSTrv3l3a4n15wdSttNWmu9QsPyHfYrcyEs2");

                var json = JsonConvert.SerializeObject(newT);
                var data = new StringContent(json, UTF8Encoding.UTF8, "application/json");
                HttpResponseMessage message = await Client.PostAsync(url, data);
                string s = await message.Content.ReadAsStringAsync();
                UObject = JsonConvert.DeserializeObject<U>(s);

            }
            return UObject;
        }

    }
}
