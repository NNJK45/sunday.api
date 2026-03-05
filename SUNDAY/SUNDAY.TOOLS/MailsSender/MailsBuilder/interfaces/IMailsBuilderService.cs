namespace SUNDAY.TOOLS.MailsSender.MailsBuilder.interfaces
{
    /// <summary>
    /// encapsulate all the description of all the method that are needed to manage mail builder
    /// </summary>
    public interface IMailsBuilderService
    {

        /// <summary>
        ///  describe method that are needed to build email template
        /// </summary>
        /// <returns></returns>
        Task<string> BuildRegistrationEmailTemplate(string username, string code);
        /// <summary>
        /// describe method that are needed to build email template
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <param name="managerName"></param>
        /// <param name="role"></param>
        /// <returns></returns>
        Task<string> BuildCreateSubAccountEmailTemplate(string name, string userName, string password, string managerName, string role);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="managerName"></param>
        /// <param name="role"></param>
        /// <returns></returns>
        Task<string> BuildRemoveSubAccountEmailTemplate(string name, string managerName, string role);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="eventTitle"></param>
        /// <param name="eventStartDate"></param>
        /// <param name="eventEndDate"></param>
        /// <param name="address"></param>
        /// <param name="eventCover"></param>
        /// <returns></returns>
        Task<string> BuildUserFundingEmailTemplate(
          string userName, string eventTitle,
          string eventStartDate, string eventEndDate, string address,
          string eventCover);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="eventTitle"></param>
        /// <param name="donationName"></param>
        /// <param name="donationDate"></param>
        /// <param name="donationAmount"></param>
        /// <param name="eventStartDate"></param>
        /// <param name="eventEndDate"></param>
        /// <param name="address"></param>
        /// <param name="eventCover"></param>
        /// <returns></returns>
        Task<string> BuildOrganizerFundingEmailTemplate(
         string userName, string eventTitle, string donationName,
         string donationDate, string donationAmount,
         string eventStartDate, string eventEndDate, string address,
         string eventCover);



        /// <summary>
        ///  describe method that are needed to build email template
        /// </summary>
        /// <returns></returns>
        Task<string> BuildWithDrawsEmailTemplate(string username, string code);

        /// <summary>
        ///  describe method that are needed to build remove account email template
        /// </summary>
        /// <returns></returns>
        Task<string> BuildRemoveAccountEmailTemplate(string name);
        /// <summary>
        ///  describe method that are needed to build email template
        /// </summary>
        /// <returns></returns>
        Task<string> BuildDiffusionEventEmailTemplate(string userName, string eventTitle, string eventStartDate, string eventEndDate, string address, bool created);
        /// <summary>
        ///  describe method that are needed to build email template
        /// </summary>
        /// <returns></returns>
        Task<string> BuildInvitationEventEmailTemplate(string code, string userName, string eventTitle,
            string eventStartDate, string eventEndDate, string address, string onLineMeetUrl,
            string price, string eventCover, string contact, string invitation);

        /// <summary>
        ///  describe method that are needed to build email template
        /// </summary>
        /// <returns></returns>
        Task<string> BuildEndDiffusionEventEmailTemplate(string userName, string eventTitle, string eventCover);


        Task<string> BuildTeamMailMessage(string language, string name,
            string companyName, string emailAddress,
            string phoneNumber, string message);

        /// <summary>
        ///  describe method that are needed to build email template
        /// </summary>
        /// <returns></returns>
        Task<string> BuildReservationCodeEventEmailTemplate(string code, string userName, string eventTitle,
          string eventStartDate, string eventEndDate, string address,
          string price, string eventCover, string contact, string qrCodeTicket);

    }
}
