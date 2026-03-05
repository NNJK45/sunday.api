namespace SUNDAY.TOOLS.MailsSender.MailsSender.interfaces
{
    public interface IMailsSenderService
    {

        /// <summary>
        ///  describe method that are needed to send registration code mail message
        /// </summary>
        /// <param name="language"></param>
        /// <param name="name"></param>
        /// <param name="receiver"></param>
        /// <returns></returns>
        Task<bool> SendRegistrationMailMessage(string language, string name, string receiver, string code);

        /// <summary>
        /// describe method that are needed to send create sub account password mail message to user
        /// </summary>
        /// <param name="language"></param>
        /// <param name="name"></param>
        /// <param name="receiver"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        Task<bool> SendCreateSubAccountMailMessage(string language, string name, string receiver, string password, string manager, string role);

        /// <summary>
        /// Describe method that are needed to send create sub account password mail message to user
        /// </summary>
        /// <param name="language"></param>
        /// <param name="name"></param>
        /// <param name="manager"></param>
        /// <param name="role"></param>
        /// <returns></returns>
        Task<bool> SendRemoveSubAccountMailMessage(string language, string receiver, string name, string manager, string role);

        /// <summary>
        ///  describe method that are needed to send registration code mail message
        /// </summary>
        /// <param name="language"></param>
        /// <param name="name"></param>
        /// <param name="receiver"></param>
        /// <returns></returns>
        Task<bool> SendWithdrawsMailMessage(string language, string name, string receiver, string code);

        /// <summary>
        /// describe method that are needed to send remove account code mail message
        /// </summary>
        /// <param name="language"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        Task<bool> SendRemoveAccountMailMessage(string language, string name, string email);
        /// <summary>
        ///  describe method that are needed to build email template
        /// </summary>
        /// <returns></returns>
        Task<bool> SendDiffusionEventEmailTemplate(string language, string userName, string eventTitle,
            string eventStartDate, string eventEndDate, string address, string receiver, bool created);

        /// <summary>
        ///  describe method that are needed to build email template
        /// </summary>
        /// <returns></returns>
        Task<bool> SendInvitationEventEmailTemplate(string language, string code,
            string userName, string organisateur, string enmailOrganisateur, string phoneOrganisateur,
            string eventTitle, string eventStartDate, string eventStartHour, string eventEndDate, string eventEndHour,
            string address, string onLineMeetUrl, string price, string eventCover, string contact, string receiver, string invitationLink);

        /// <summary>
        ///  describe method that are needed to build email template
        /// </summary>
        /// <returns></returns>
        Task<bool> SendEndDiffusionEventEmailTemplate(string language, string userName, string eventTitle, string eventCover, string receiver);


        Task<bool> BuildTeamMailMessage(string language, string name,
            string companyName, string emailAddress,
            string phoneNumber, string subject, string message);

        Task<bool> SendReservationCodeEventEmailTemplate(string language, string code,
            string userName, string eventTitle, string eventStartDate, string eventStartHour, string eventEndDate, string eventEndHour,
            string address, string price, string eventCover, string contact, string receiver, string qrCodeTicketLink);

        Task<bool> SendUserFundingEmailTemplate(string language,
            string userName, string eventTitle, string eventStartDate,
            string eventStartHour, string eventEndDate, string eventEndHour,
            string address, string eventCover, string receiver);

        Task<bool> SendOrganizerFundingEmailTemplate(string language,
            string userName, string eventTitle, string donationName, string donationAmount, string donationDate,
            string eventStartDate,
            string eventStartHour, string eventEndDate, string eventEndHour,
            string address, string eventCover, string receiver);
    }
}
