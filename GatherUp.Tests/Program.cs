using System;
using System.IO;
using GatherUp.Core.interfaces;
using GatherUp.Core.DO;
using GatherUp.Infrastructure.Memory;
using GatherUp.Infrastructure.Services;
using GatherUp.BL.Services;

namespace GatherUp.Tests
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. אתחול ריפוזיטוריות בזיכרון
            var eventRepo = new MemoryRepository<GatherEvent>();
            var participantRepo = new MemoryRepository<Participant>();
            var vendorRepo = new MemoryRepository<VendorAllocation>();
            var pollRepo = new MemoryRepository<Poll>();
            var personRepo = new MemoryRepository<Person>();

            // 2. שירות מייל שמייצר קבצים
            var emailFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "out_emails");
            var emailService = new FileEmailService(emailFolder);

            // 3. בנייה ידנית של שירותי BL
            var eventService = new EventService(eventRepo);
            var participantService = new ParticipantService(participantRepo, eventRepo);
            var budgetService = new BudgetService(eventRepo, participantRepo, vendorRepo);
            var pollService = new PollService(pollRepo, participantRepo, eventRepo);
            var notificationService = new NotificationService(eventRepo, participantRepo, personRepo, emailService);

            // 4. נתונים לדוגמה
            var demoEvent = new GatherEvent
            {
                Id = 1,
                Name = "Demo Party",
                Date = DateTime.Today.AddDays(10),
                Location = "Community Hall"
            };
            eventRepo.Add(demoEvent);

            var p1 = new Participant
            {
                Id = 1,
                Name = "Alice",
                Email = "alice@example.com",
                HasPaid = false,
                ContactPreferences = ContactPreference.Email
            };

            var p2 = new Participant
            {
                Id = 2,
                Name = "Bob",
                Email = "bob@example.com",
                HasPaid = true,
                AmountContributed = 50m,
                ContactPreferences = ContactPreference.Email
            };

            participantRepo.Add(p1);
            participantRepo.Add(p2);

            demoEvent.ParticipantIds.Add(p1.Id);
            demoEvent.ParticipantIds.Add(p2.Id);
            eventRepo.Update(demoEvent);

            // 5. קריאה לשירותים
            notificationService.SendReminderToParticipants(demoEvent.Id);
            notificationService.SendEventUpdatedNotification(demoEvent.Id);

            Console.WriteLine("Demo complete. Check the out_emails folder in the runtime directory.");
        }
    }
}