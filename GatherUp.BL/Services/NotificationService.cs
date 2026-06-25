using GatherUp.BL.Interfaces;
using GatherUp.Core.DO;
using GatherUp.Core.interfaces;
using System.Linq;

namespace GatherUp.BL.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IRepository<GatherEvent> _eventRepository;
        private readonly IRepository<Participant> _participantRepository;
        private readonly IRepository<Person> _personRepository;
        private readonly IEmailService _emailService;

        public NotificationService(
            IRepository<GatherEvent> eventRepository,
            IRepository<Participant> participantRepository,
            IRepository<Person> personRepository,
            IEmailService emailService)
        {
            _eventRepository = eventRepository;
            _participantRepository = participantRepository;
            _personRepository = personRepository;
            _emailService = emailService;
        }

        public void SendEventUpdatedNotification(int eventId)
        {
            var evt = _eventRepository.GetById(eventId);
            if (evt == null) return;

            foreach (var p in GetParticipants(evt))
            {
                if (HasEmailPref(p))
                    _emailService.Send(p.Email,
                        $"עדכון לאירוע: {evt.Name}",
                        $"פרטי האירוע '{evt.Name}' עודכנו.\nתאריך: {evt.Date:dd/MM/yyyy}\nמיקום: {evt.Location}");
            }
        }

        public void SendNewPollNotification(int eventId)
        {
            var evt = _eventRepository.GetById(eventId);
            if (evt == null) return;

            foreach (var p in GetParticipants(evt))
            {
                if (HasEmailPref(p))
                    _emailService.Send(p.Email,
                        $"סקר חדש לאירוע: {evt.Name}",
                        $"פורסם סקר חדש עבור האירוע '{evt.Name}'. היכנס למערכת כדי להשיב.");
            }
        }

        public void SendReminderToParticipants(int eventId)
        {
            var evt = _eventRepository.GetById(eventId);
            if (evt == null) return;

            var unpaid = GetParticipants(evt).Where(p => p.IsAttending == true && !p.HasPaid);
            foreach (var p in unpaid)
            {
                if (HasEmailPref(p))
                    _emailService.Send(p.Email,
                        $"תזכורת תשלום – {evt.Name}",
                        $"שלום {p.Name},\nטרם שילמת עבור האירוע '{evt.Name}'.\nסכום לתשלום: {evt.PricePerParticipant} ₪\nאמצעי תשלום: {evt.PaymentMethods}");
            }
        }

        // שלב ג' - שליחת הזמנות לכל המשתתפים
        public void SendInvitationsToAll(int eventId)
        {
            var evt = _eventRepository.GetById(eventId);
            if (evt == null) return;

            foreach (var p in GetParticipants(evt))
            {
                _emailService.Send(p.Email,
                    $"הזמנה לאירוע: {evt.Name}",
                    $"שלום {p.Name},\n\nאתה/את מוזמן/ת לאירוע '{evt.Name}'.\n" +
                    $"תאריך: {evt.Date:dd/MM/yyyy}\nמיקום: {evt.Location}\n" +
                    $"מחיר: {evt.PricePerParticipant} ₪\nאמצעי תשלום: {evt.PaymentMethods}\n\n" +
                    $"אנא אשר/י הגעה במערכת.");
            }

            // הזמנה לבעל האירוע
            var host = _personRepository.GetById(evt.HostId);
            if (host != null)
                _emailService.Send(host.Email,
                    $"הזמנה מיוחדת – {evt.Name}",
                    $"שלום {host.Name},\n\nאנו שמחים להזמינך לאירוע המיוחד '{evt.Name}'.\nתאריך: {evt.Date:dd/MM/yyyy}\nמיקום: {evt.Location}");
        }

        // שלב ז' - התראה למנהל על אישור הגעה
        public void NotifyManagerAttendanceConfirmed(int eventId, string participantName)
        {
            var evt = _eventRepository.GetById(eventId);
            if (evt == null) return;

            var manager = _personRepository.GetById(evt.ManagerId);
            if (manager == null) return;

            _emailService.Send(manager.Email,
                $"אישור הגעה – {evt.Name}",
                $"שלום {manager.Name},\n{participantName} אישר/ה הגעה לאירוע '{evt.Name}'.");
        }

        // שלב ז' - התראה למנהל על קבלת תשלום
        public void NotifyManagerPaymentReceived(int eventId, string participantName, decimal amount)
        {
            var evt = _eventRepository.GetById(eventId);
            if (evt == null) return;

            var manager = _personRepository.GetById(evt.ManagerId);
            if (manager == null) return;

            _emailService.Send(manager.Email,
                $"תשלום התקבל – {evt.Name}",
                $"שלום {manager.Name},\n{participantName} שילם/ה {amount} ₪ עבור האירוע '{evt.Name}'.");
        }

        private System.Collections.Generic.IEnumerable<Participant> GetParticipants(GatherEvent evt) =>
            evt.ParticipantIds
               .Select(id => _participantRepository.GetById(id))
               .Where(p => p != null)!;

        private static bool HasEmailPref(Participant p) =>
            (p.ContactPreferences & ContactPreference.Email) == ContactPreference.Email;
    }
}
