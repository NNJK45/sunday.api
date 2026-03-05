using Microsoft.AspNetCore.Mvc;
using SUNDAY.DTO.Participant.Results;
using SUNDAY.REPOSITORIES.Participants.Interfaces;
using SUNDAY.SECURITY.Validation;

namespace SUNDAY.API.Controllers
{
    [Route("api/participants")]
    [ApiController]
    public class ParticipantsController : ControllerBase
    {
        private readonly IParticipantsRepository _participantsRepository;
        public ParticipantsController(IParticipantsRepository participantsRepository)
        {
            _participantsRepository = participantsRepository;
        }

        [HttpGet("participants")]
        public async Task<List<ParticipantResult>>
            GetEventParticipantsByEventCode([FromQuery] string code)
        {
            List<ParticipantResult> results = new List<ParticipantResult>();
            try
            {
                results = await _participantsRepository.GetEventParticipantsByEventCode(code);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }

        [HttpGet("event/participants")]
        [APIKEYValidation]
        public async Task<List<EventParticipantResult>> GetUserEventParticipants([FromQuery] string eventId,
            [FromQuery] int pageNumber, [FromQuery] int numberPerPage)
        {
            List<EventParticipantResult> results = new List<EventParticipantResult>();
            try
            {
                results = await _participantsRepository.GetUserEventParticipants(eventId, pageNumber, numberPerPage);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }

        [HttpGet("event/participants/count")]
        [APIKEYValidation]
        public async Task<ParticipantCountResult> GetUserEventParticipantsCount([FromQuery] string eventId)
        {
            ParticipantCountResult result = new ParticipantCountResult();
            try
            {
                result = await _participantsRepository.GetEventParticipantCountAsync(eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return result;
        }

        [HttpGet("event/participants/present")]
        [APIKEYValidation]
        public async Task<List<EventParticipantResult>> GetUserEventPresentParticipants([FromQuery] string eventId,
            [FromQuery] int pageNumber, [FromQuery] int numberPerPage)
        {
            List<EventParticipantResult> results = new List<EventParticipantResult>();
            try
            {
                results = await _participantsRepository.GetUserEventPresentParticipants(eventId, pageNumber, numberPerPage);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }

        [HttpGet("event/participants/abscent")]
        [APIKEYValidation]
        public async Task<List<EventParticipantResult>> GetUserEventAbscentParticipants([FromQuery] string eventId,
            [FromQuery] int pageNumber, [FromQuery] int numberPerPage)
        {
            List<EventParticipantResult> results = new List<EventParticipantResult>();
            try
            {
                results = await _participantsRepository.GetUserEventAbscentParticipants(eventId, pageNumber, numberPerPage);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }

        [HttpGet("event/participants/download")]
        //[APIKEYValidation]
        public async Task<ListLinkResult?> DownloadUserEventParticipantsFileAsync([FromQuery] string eventId)
        {
            ListLinkResult? results = null;
            try
            {
                results = await _participantsRepository.DownloadUserEventParticipantsFileAsync(eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }
        [HttpGet("event/participants/download/present")]
        //[APIKEYValidation]
        public async Task<ListLinkResult?> DownloadUserEventPresentParticipantsFileAsync([FromQuery] string eventId)
        {
            ListLinkResult? results = null;
            try
            {
                results = await _participantsRepository.DownloadUserEventPresentParticipantsFileAsync(eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }

        [HttpGet("event/participants/download/abscent")]
        //[APIKEYValidation]
        public async Task<ListLinkResult?> DownloadUserEventAbscentParticipantsFileAsync([FromQuery] string eventId)
        {
            ListLinkResult? results = null;
            try
            {
                results = await _participantsRepository.DownloadUserEventAbscentParticipantsFileAsync(eventId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return results;
        }

        [HttpGet("download/ticket")]
        [APIKEYValidation]
        public async Task<ListLinkResult?> DownloadParticipantTicket([FromQuery] string participantId)
        {
            ListLinkResult? result = default;
            try
            {
                result = await _participantsRepository.DownloadParticipantTicket(participantId);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return result;
        }
    }
}
