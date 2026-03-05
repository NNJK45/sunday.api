using Microsoft.Extensions.Configuration;
using SUNDAY.TOOLS.Mails.Interfaces;
using SUNDAY.TOOLS.MailsSender.MailsBuilder.interfaces;
using SUNDAY.TOOLS.MailsSender.MailsSender.interfaces;

namespace SUNDAY.TOOLS.MailsSender.MailsSender
{
    public class MailsSenderService : IMailsSenderService
    {
        private IMailsBuilderService _mailsBuilderService;
        private IMailsUtilsServices _mailsUtilsService;
        private string _sender;
        private readonly IConfiguration _configuration;

        /// <summary>
        /// instantiate default mails sender service
        /// </summary>
        /// <param name="mailsUtilsService"></param>
        public MailsSenderService(IMailsUtilsServices mailsUtilsService,
            IMailsBuilderService mailsBuilderService, IConfiguration configuration)
        {
            this._mailsUtilsService = mailsUtilsService;
            this._mailsBuilderService = mailsBuilderService;
            _configuration = configuration;
            this._sender = _configuration["mailSender"]!;
        }

        /// <summary>
        /// / implement method that are needed to send mail message with welcome message
        /// </summary>
        /// <param name="language"></param>
        /// <param name="name"></param>
        /// <param name="receiver"></param>
        /// <returns></returns>
        public async Task<bool> SendRegistrationMailMessage(string language, string name, string receiver, string code)
        {
            bool isSend = false;
            string subject = "";
            switch (language.ToLower().Trim())
            {
                case "french":
                    subject = "Inscription sur SUNDAY terminée";
                    break;
                case "english":
                    subject = "Registration on SUNDAY completed";
                    break;
                default:
                    subject = "Registration on SUNDAY completed";
                    break;
            }

            string template = await this._mailsBuilderService.BuildRegistrationEmailTemplate(name, code);
            isSend = await this._mailsUtilsService.SendMails(subject, template, true, this._sender, new List<string>() { receiver, this._sender });
            return await Task.FromResult(isSend);
        }

        /// <summary>
        /// / implement method that are needed to send mail message with welcome message
        /// </summary>
        /// <param name="language"></param>
        /// <param name="name"></param>
        /// <param name="receiver"></param>
        /// <returns></returns>
        public async Task<bool> SendCreateSubAccountMailMessage(string language, string name, string receiver, string password, string manager, string role)
        {
            bool isSend = false;
            string subject = "";
            switch (language.ToLower().Trim())
            {
                case "french":
                    subject = "Creation d'un sous compte sur SUNDAY terminée";
                    break;
                case "english":
                    subject = "SubAccount creation on SUNDAY completed";
                    break;
                default:
                    subject = "SubAccount creation on SUNDAY completed";
                    break;
            }

            string template = await this._mailsBuilderService.BuildCreateSubAccountEmailTemplate(name, receiver, password, manager, role);
            isSend = await this._mailsUtilsService.SendMails(subject, template, true, this._sender, new List<string>() { receiver, this._sender });
            return await Task.FromResult(isSend);
        }

        /// <summary>
        /// / implement method that are needed to send mail message with welcome message
        /// </summary>
        /// <param name="language"></param>
        /// <param name="name"></param>
        /// <param name="receiver"></param>
        /// <returns></returns>
        public async Task<bool> SendRemoveSubAccountMailMessage(string language, string receiver, string name, string manager, string role)
        {
            bool isSend = false;
            string subject = "";
            switch (language.ToLower().Trim())
            {
                case "french":
                    subject = "Suppression d'un sous compte sur SUNDAY terminée";
                    break;
                case "english":
                    subject = "SubAccount Remove on SUNDAY completed";
                    break;
                default:
                    subject = "SubAccount Remove on SUNDAY completed";
                    break;
            }

            string template = await this._mailsBuilderService.BuildRemoveSubAccountEmailTemplate(name, manager, role);
            isSend = await this._mailsUtilsService.SendMails(subject, template, true, this._sender, new List<string>() { receiver, this._sender });
            return await Task.FromResult(isSend);
        }

        /// <summary>
        /// / implement method that are needed to send mail message with welcome message
        /// </summary>
        /// <param name="language"></param>
        /// <param name="name"></param>
        /// <param name="receiver"></param>
        /// <returns></returns>
        public async Task<bool> SendWithdrawsMailMessage(string language, string name, string receiver, string code)
        {
            bool isSend = false;
            string subject = "";
            switch (language.ToLower().Trim())
            {
                case "french":
                    subject = "Retrait d'argent sur SUNDAY";
                    break;
                case "english":
                    subject = "Withdraws on SUNDAY";
                    break;
                default:
                    subject = "Withdraws on SUNDAY";
                    break;
            }

            string template = await this._mailsBuilderService.BuildWithDrawsEmailTemplate(name, code);
            isSend = await this._mailsUtilsService.SendMails(subject, template, true, this._sender, new List<string>() { receiver, this._sender });
            return await Task.FromResult(isSend);
        }

        public async Task<bool> SendDiffusionEventEmailTemplate(string language, string userName,
            string eventTitle, string eventStartDate, string eventEndDate, string address, string receiver, bool created)
        {
            bool isSend = false;
            string subject = "";
            switch (language.ToLower().Trim())
            {
                case "french":
                    subject = created ? "Diffusion  évènement" : "Mis à jour de l'évènement";
                    break;
                case "english":
                    subject = created ? "Event diffusion" : "Updated Event";
                    break;
                default:
                    subject = created ? "Event diffusion" : "Updated Event";
                    break;
            }

            string template = await this._mailsBuilderService.BuildDiffusionEventEmailTemplate(userName, eventTitle, eventStartDate, eventEndDate, address, created);
            isSend = await this._mailsUtilsService.SendMails(subject, template, true, this._sender, new List<string>() { receiver, this._sender });
            return await Task.FromResult(isSend);
        }

        public async Task<bool> SendEndDiffusionEventEmailTemplate(string language, string userName, string eventTitle, string eventCover, string receiver)
        {
            bool isSend = false;
            string subject = "";
            switch (language.ToLower().Trim())
            {
                case "french":
                    subject = "Fin de diffusion  d'évènement";
                    break;
                case "english":
                    subject = "End event diffusion";
                    break;
                default:
                    subject = "End event diffusion";
                    break;
            }

            string template = await this._mailsBuilderService.BuildEndDiffusionEventEmailTemplate(userName, eventTitle, eventCover);
            isSend = await this._mailsUtilsService.SendMails(subject, template, true, this._sender, new List<string>() { receiver, this._sender });
            return await Task.FromResult(isSend);
        }

        public async Task<bool> SendInvitationEventEmailTemplate(string language, string code,
            string userName, string organisateur, string enmailOrganisateur, string phoneOrganisateur,
            string eventTitle, string eventStartDate, string eventStartHour, string eventEndDate, string eventEndHour,
            string address, string onLineMeetUrl, string price,
            string eventCover, string contact, string receiver, string invitationLink)
        {
            bool isSend = false;
            string subject = "";
            switch (language.ToLower().Trim())
            {
                case "french":
                    subject = "Invitation à " + eventTitle;
                    break;
                case "english":
                    subject = "Invitation at " + eventTitle;
                    break;
                default:
                    subject = "Invitation  at " + eventTitle;
                    break;
            }

            string template = await this._mailsBuilderService.BuildInvitationEventEmailTemplate(code, userName, eventTitle, eventStartDate + " " + eventStartHour,
                eventEndDate + " " + eventEndHour, address, onLineMeetUrl, price, eventCover, contact, invitationLink);
            isSend = await this._mailsUtilsService.SendMails(subject, template, true, this._sender, new List<string>() { receiver, this._sender });
            return await Task.FromResult(isSend);
        }

        public async Task<bool> SendUserFundingEmailTemplate(string language,
            string userName, string eventTitle, string eventStartDate,
            string eventStartHour, string eventEndDate, string eventEndHour,
            string address, string eventCover, string receiver)
        {
            bool isSend = false;
            string subject = "";
            switch (language.ToLower().Trim())
            {
                case "french":
                    subject = "Vous faites une différence – Merci pour votre soutien à " + eventTitle; ;
                    break;
                case "english":
                    subject = "You’re making a difference – Thank you for supporting " + eventTitle;
                    break;
                default:
                    subject = "You’re making a difference – Thank you for supporting " + eventTitle;
                    break;
            }

            string template = await this._mailsBuilderService.BuildUserFundingEmailTemplate(userName, eventTitle, eventStartDate + " " + eventStartHour,
                eventEndDate + " " + eventEndHour, address, eventCover);
            isSend = await this._mailsUtilsService.SendMails(subject, template, true, this._sender, new List<string>() { receiver, this._sender });
            return await Task.FromResult(isSend);
        }


        public async Task<bool> SendOrganizerFundingEmailTemplate(string language,
            string userName, string eventTitle, string donationName, string donationAmount, string donationDate,
            string eventStartDate,
            string eventStartHour, string eventEndDate, string eventEndHour,
            string address, string eventCover, string receiver)
        {
            bool isSend = false;
            string subject = "";
            switch (language.ToLower().Trim())
            {
                case "french":
                    subject = "Bonne nouvelle pour votre événement  " + eventTitle; ;
                    break;
                case "english":
                    subject = "Good news regarding your event " + eventTitle;
                    break;
                default:
                    subject = "Good news regarding your event " + eventTitle;
                    break;
            }

            string template = await this._mailsBuilderService.BuildOrganizerFundingEmailTemplate(
                userName, eventTitle, donationName, donationDate, donationAmount, eventStartDate + " " + eventStartHour,
                eventEndDate + " " + eventEndHour, address, eventCover);
            isSend = await this._mailsUtilsService.SendMails(subject, template, true, this._sender, new List<string>() { receiver, this._sender });
            return await Task.FromResult(isSend);
        }


        public async Task<bool> BuildTeamMailMessage(string language, string name,
            string companyName, string emailAddress, string phoneNumber, string subject, string message)
        {
            bool isSend = false;
            string mail = await this._mailsBuilderService.BuildTeamMailMessage(language, name, companyName,
                emailAddress, phoneNumber, message);
            isSend = await this._mailsUtilsService.SendMails(subject, mail, true, this._sender, new List<string>() { "infos@sundaycommodities.com" });
            return isSend;
        }

        public async Task<bool> SendRemoveAccountMailMessage(string language, string name, string email)
        {
            bool isSend = false;
            string subject = "";
            switch (language.ToLower().Trim())
            {
                case "french":
                    subject = "Suppression de compte sur SUNDAY terminée";
                    break;
                case "english":
                    subject = "Remove account on SUNDAY completed";
                    break;
                default:
                    subject = "Remove account on SUNDAY completed";
                    break;
            }

            string template = await this._mailsBuilderService.BuildRemoveAccountEmailTemplate(name);
            isSend = await this._mailsUtilsService.SendMails(subject, template, true, this._sender, new List<string>() { email, this._sender });
            return await Task.FromResult(isSend);
        }

        public async Task<bool> SendReservationCodeEventEmailTemplate(string language,
            string code, string userName, string eventTitle, string eventStartDate,
            string eventStartHour, string eventEndDate, string eventEndHour,
            string address, string price, string eventCover, string contact, string receiver,
            string qrCodeTicketLink)
        {
            bool isSend = false;
            string subject = "";
            switch (language.ToLower().Trim())
            {
                case "french":
                    subject = "Code de paiement pour " + eventTitle;
                    break;
                case "english":
                    subject = "Payment code for " + eventTitle;
                    break;
                default:
                    subject = "Payment code for " + eventTitle;
                    break;
            }

            string template = await this._mailsBuilderService.BuildReservationCodeEventEmailTemplate(code, userName,
                eventTitle, eventStartDate + " " + eventStartHour,
                eventEndDate + " " + eventEndHour, address, price, eventCover, contact, qrCodeTicketLink);
            isSend = await this._mailsUtilsService.SendMails(subject, template, true, this._sender,
                new List<string>() { receiver, this._sender });
            return await Task.FromResult(isSend);
        }
    }
}
