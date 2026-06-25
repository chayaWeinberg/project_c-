using GatherUp.API.Models;
using GatherUp.BL.Interfaces;
using GatherUp.Core.DO;
using Microsoft.AspNetCore.Mvc;

namespace GatherUp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParticipantsController : ControllerBase
    {
        private readonly IParticipantService _participantService;
        private readonly INotificationService _notificationService;
        private readonly IPersonService _personService;

        public ParticipantsController(IParticipantService participantService,
            INotificationService notificationService, IPersonService personService)
        {
            _participantService = participantService;
            _notificationService = notificationService;
            _personService = personService;
        }

        [HttpGet("event/{eventId}")]
        public IActionResult GetByEvent(int eventId)
        {
            return Ok(_participantService.GetParticipantsByEvent(eventId));
        }

        // רק מנהל האירוע יכול להוסיף משתתפים (שלב ב')
        [HttpPost("event/{eventId}")]
        public IActionResult AddToEvent(int eventId, [FromBody] AddParticipantRequest request, [FromQuery] int userId)
        {
            if (!_personService.IsEventManager(userId, eventId))
                return StatusCode(403, new { error = "רק מנהל האירוע יכול להוסיף משתתפים" });

            var participant = new Participant
            {
                Name = request.Name,
                Email = request.Email,
                ContactPreferences = (ContactPreference)request.ContactPreferences
            };

            _participantService.AddParticipantToEvent(eventId, participant);
            return Ok(participant);
        }

        // שלב ד' - אישור הגעה + התראה למנהל (שלב ז')
        [HttpPatch("{participantId}/attendance")]
        public IActionResult UpdateAttendance(int participantId, [FromBody] UpdateAttendanceRequest request, [FromQuery] int eventId)
        {
            var participant = _personService.GetById(participantId);
            _participantService.UpdateAttendance(participantId, request.IsAttending);

            if (request.IsAttending == true && eventId > 0 && participant != null)
                _notificationService.NotifyManagerAttendanceConfirmed(eventId, participant.Name);

            return Ok(new { message = "נוכחות עודכנה" });
        }

        // סימון תשלום + התראה למנהל (שלב ז')
        [HttpPatch("{participantId}/payment")]
        public IActionResult MarkPaid(int participantId, [FromBody] MarkPaidRequest request)
        {
            var participant = _personService.GetById(participantId);
            _participantService.MarkAsPaid(participantId, request.EventId, request.Amount);

            if (participant != null)
                _notificationService.NotifyManagerPaymentReceived(request.EventId, participant.Name, request.Amount);

            return Ok(new { message = "תשלום עודכן" });
        }

        // שלח תזכורות לטרם-משלמים (שלב ו')
        [HttpPost("event/{eventId}/reminders")]
        public IActionResult SendReminders(int eventId, [FromQuery] int userId)
        {
            if (!_personService.IsEventManager(userId, eventId))
                return StatusCode(403, new { error = "רק מנהל האירוע יכול לשלוח תזכורות" });

            _notificationService.SendReminderToParticipants(eventId);
            return Ok(new { message = "תזכורות נשלחו" });
        }
    }
}
