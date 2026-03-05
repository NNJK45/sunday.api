using SUNDAY.TOOLS.Mails.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace SUNDAY.TOOLS.Mails
{
    public class MailsUtilsServices : IMailsUtilsServices
    {
        public  string _smtpServer { private set; get; }
        public string _smtpUserName { private set; get; }
        public string _smtpPassword { private set; get; }
        public int _smtpPort { private set; get; }
        public bool _sslEnable { private set; get; }

        /// <summary>
        /// instantiate defalt mils utils service
        /// </summary>
        /// <param name="smtpServe"></param>
        /// <param name="smtpUserName"></param>
        /// <param name="smtpPassword"></param>
        /// <param name="smtpPort"></param>
        /// <param name="sslEnable"></param>
        public MailsUtilsServices(string smtpServe,
            string smtpUserName, string smtpPassword, int smtpPort, bool sslEnable )
        {
            this._smtpServer = smtpServe;
            this._smtpPassword = smtpPassword;
            this._smtpPort = smtpPort;
            this._smtpUserName = smtpUserName;
            this._sslEnable = sslEnable;
        }


        /// <summary>
        /// implement method method that are needed to send mails.
        /// </summary>
        /// <param name="subject"></param>
        /// <param name="message"></param>
        /// <param name="isHtml"></param>
        /// <param name="sender"></param>
        /// <param name="receivers"></param>
        /// <returns></returns>
        public async Task<bool> SendMails(string subject, string message, bool isHtml, string sender, List<string> receivers)
        {
            bool isSend = false;
            SmtpClient client = new SmtpClient();
            MailMessage mailMessage = new MailMessage();
            mailMessage.From = new MailAddress(sender);
            foreach (string receiver in receivers)
            {
                if (receiver != null && receiver.Trim().Length > 0)
                {
                    mailMessage.To.Add(receiver.Trim());
                }
            }

            mailMessage.Subject = subject;
            mailMessage.IsBodyHtml = isHtml;
            mailMessage.Body = message;
            client.Port = this._smtpPort;
            client.Host = this._smtpServer;
            client.EnableSsl = this._sslEnable;
            client.Credentials = new NetworkCredential(this._smtpUserName, this._smtpPassword);
            client.DeliveryMethod = SmtpDeliveryMethod.Network;
            client.Send(mailMessage);
            isSend = true;
            return await Task.FromResult(isSend);
        }
    }
}
