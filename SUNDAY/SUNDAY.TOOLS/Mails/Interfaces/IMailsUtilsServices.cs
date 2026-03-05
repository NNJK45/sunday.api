using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SUNDAY.TOOLS.Mails.Interfaces
{
    /// <summary>
    /// encapsulate all the description of methods that are needed to manage mails utils service
    /// </summary>
    public interface IMailsUtilsServices
    {
        /// <summary>
        /// describe method that are needed to send mails
        /// </summary>
        /// <param name="subject"></param>
        /// <param name="message"></param>
        /// <param name="isHtml"></param>
        /// <param name="sender"></param>
        /// <param name="receivers"></param>
        /// <returns></returns>
        Task<bool> SendMails(string subject, string message, bool isHtml, string sender, List<string> receivers);
    }
}
