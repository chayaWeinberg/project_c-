using GatherUp.API.Models;
using GatherUp.BL.Interfaces;
using GatherUp.Core.DO;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace GatherUp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;
        private readonly IPersonService _personService;
        private readonly INotificationService _notificationService;

        public EventsController(IEventService eventService, IPersonService personService, INotificationService notificationService)
        {
            _eventService = eventService;
            _personService = personService;
            _notificationService = notificationService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_eventService.GetAllEvents());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(_eventService.GetEventById(id));
        }

        [HttpPost]
        public IActionResult Create([FromBody] AddEventRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                return BadRequest(new { error = "שם האירוע הוא שדה חובה" });

            var all = _eventService.GetAllEvents().ToList();

            var evt = new GatherEvent
            {
                Id = all.Any() ? all.Max(e => e.Id) + 1 : 1,
                Name = request.Name,
                Date = request.Date,
                Location = request.Location,
                Description = request.Description ?? string.Empty,
                PricePerParticipant = request.PricePerParticipant,
                PaymentMethods = request.PaymentMethods ?? string.Empty,
                ManagerId = request.ManagerId > 0 ? request.ManagerId : 1,
                HostId = request.HostId > 0 ? request.HostId : 1
            };

            _eventService.AddEvent(evt);
            return Ok(evt);
        }

        // שלב ג' - שליחת הזמנות לכל המשתתפים
        [HttpPost("{id}/invite")]
        public IActionResult SendInvitations(int id, [FromQuery] int userId)
        {
            if (!_personService.IsEventManager(userId, id))
                return StatusCode(403, new { error = "רק מנהל האירוע יכול לשלוח הזמנות" });

            _notificationService.SendInvitationsToAll(id);
            return Ok(new { message = "הזמנות נשלחו לכל המשתתפים ולבעל האירוע" });
        }

        // שלב ז' - הודעה על עדכון אירוע לכל המנויים
        [HttpPost("{id}/notify-update")]
        public IActionResult NotifyUpdate(int id, [FromQuery] int userId)
        {
            if (!_personService.IsEventManager(userId, id))
                return StatusCode(403, new { error = "רק מנהל האירוע יכול לשלוח עדכונים" });

            _notificationService.SendEventUpdatedNotification(id);
            return Ok(new { message = "עדכון נשלח לכל המנויים" });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UpdateEventRequest request, [FromQuery] int userId)
        {
            if (!_personService.IsEventManager(userId, id))
                return StatusCode(403, new { error = "רק מנהל האירוע יכול לעדכן" });

            var evt = _eventService.GetEventById(id);
            evt.Name = request.Name;
            evt.Date = request.Date;
            evt.Location = request.Location;
            if (request.Description != null) evt.Description = request.Description;
            if (request.PricePerParticipant > 0) evt.PricePerParticipant = request.PricePerParticipant;
            if (request.PaymentMethods != null) evt.PaymentMethods = request.PaymentMethods;

            _eventService.UpdateEvent(evt);
            return Ok(evt);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id, [FromQuery] int userId)
        {
            if (!_personService.IsEventManager(userId, id))
                return StatusCode(403, new { message = "Only event manager can delete this event" });

            _eventService.DeleteEvent(id);
            return NoContent();
        }
    }
}
