using GatherUp.API.Models;
using GatherUp.BL.Interfaces;
using GatherUp.Core.DO;
using Microsoft.AspNetCore.Mvc;

namespace GatherUp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PollsController : ControllerBase
    {
        private readonly IPollService _pollService;
        private readonly IPersonService _personService;
        private readonly INotificationService _notificationService;

        public PollsController(IPollService pollService, IPersonService personService, INotificationService notificationService)
        {
            _pollService = pollService;
            _personService = personService;
            _notificationService = notificationService;
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(_pollService.GetPollById(id));
        }

        [HttpGet("event/{eventId}")]
        public IActionResult GetByEvent(int eventId)
        {
            return Ok(_pollService.GetPollsByEvent(eventId));
        }

        [HttpGet("{id}/results")]
        public IActionResult GetResults(int id)
        {
            return Ok(_pollService.GetPollResults(id));
        }

        [HttpPost("event/{eventId}")]
        public IActionResult CreatePoll(int eventId, [FromBody] AddPollRequest request, [FromQuery] int userId)
        {
            if (!_personService.IsEventManager(userId, eventId))
                return StatusCode(403, new { message = "Only event manager can create polls" });

            var poll = new Poll
            {
                Name = request.Name,
                Description = new Description(request.Description),
                Questions = request.Questions.Select((q, i) => new PollQuestion
                {
                    Id = i + 1,
                    QuestionText = q.QuestionText,
                    Options = q.Options
                }).ToList()
            };

            _pollService.AddPollToEvent(eventId, poll);
            _notificationService.SendNewPollNotification(eventId);
            return Ok(poll);
        }

        [HttpPost("{pollId}/answers")]
        public IActionResult SubmitAnswer(int pollId, [FromBody] SubmitAnswerRequest request)
        {
            _pollService.SubmitAnswer(pollId, request.QuestionId, request.ParticipantId, request.SelectedOptionIndex);
            return Ok(new { message = "Answer submitted" });
        }
    }
}
