using Microsoft.AspNetCore.Mvc;
using SUNDAY.REPOSITORIES.Invitations.Interfaces;

namespace SUNDAY.API.Controllers
{
    [Route("api/invitations")]
    [ApiController]
    public class InvitationsController : ControllerBase
    {
        private readonly IInvitationRepository _invitationRepository;
        public InvitationsController(IInvitationRepository invitationRepository)
        {
            _invitationRepository = invitationRepository;
        }

        [HttpGet("sendMail")]
        public async void sendMail(string code)
        {
            try
            {
                await _invitationRepository.SendUserInvitation(code);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
    }
}
