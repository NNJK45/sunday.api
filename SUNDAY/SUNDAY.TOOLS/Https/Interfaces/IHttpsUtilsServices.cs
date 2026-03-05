namespace SUNDAY.TOOLS.Https.Interfaces
{
    public interface IHttpsUtilsServices
    {

        /// <summary>
        /// method that are needed to retrieve a single response
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="url"></param>
        /// <returns></returns>
        Task<T?> GetBySingle<T>(string url);

        /// <summary>
        /// Post the object
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="U"></typeparam>
        /// <param name="url"></param>
        /// <param name="newT"></param>
        /// <returns></returns>
        Task<U?> Post<T, U>(string url, T newT, int action);


    }
}
