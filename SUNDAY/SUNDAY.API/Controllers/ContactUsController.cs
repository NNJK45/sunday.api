using Hangfire;
using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.Contact.Requests;
using SUNDAY.TOOLS.MailsSender.MailsSender.interfaces;

namespace SUNDAY.API.Controllers
{
    [Route("api/contactus")]
    [ApiController]
    public class ContactUsController : ControllerBase
    {
        private readonly IMailsSenderService _mailSenderService;

        public ContactUsController(IMailsSenderService mailSenderService)
        {
            _mailSenderService = mailSenderService;
        }

        [HttpPost("send-message")]
        public bool SendMessage(ContactUsRequest request)
        {
            BackgroundJob.Enqueue(() => _mailSenderService.BuildTeamMailMessage("french", request.userName, request.companyName,
                request.emailAddress, request.phoneNumber, request.subject, request.message));
            return true;
        }
    }
}
